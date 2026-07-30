using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;
using MinBok.Services.System;

namespace MinBok.Services.Tenant;

public class TenantAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly TenantRoleService _roleService;
    private readonly ConfigService _configService;

    public TenantAuthService(AppDbContext db, IConfiguration config, TenantRoleService roleService, ConfigService configService)
    {
        _db = db;
        _config = config;
        _roleService = roleService;
        _configService = configService;
    }

    public async Task<ApiResponse> Login(TenantLoginRequest request)
    {
        var tenantUser = await _db.TenantUsers
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (tenantUser == null || !BCrypt.Net.BCrypt.Verify(request.Password, tenantUser.Password))
            return ApiResponse.Error("用户名或密码错误", 400);

        if (tenantUser.Status == 0)
            return ApiResponse.Error("账户已被禁用", 400);

        var tenant = await _db.Tenants.FindAsync(tenantUser.TenantId);
        if (tenant == null)
            return ApiResponse.Error("所属租户不存在", 400);

        // Check tenant status (password verified first to avoid account enumeration)
        switch (tenant.Status)
        {
            case -1:
                var latestReject = await _db.TenantApprovalRecords
                    .Where(r => r.TenantId == tenant.Id && r.Action == 2)
                    .OrderByDescending(r => r.CreatedAt)
                    .FirstOrDefaultAsync();
                var reason = latestReject?.Reason ?? "未知";
                return ApiResponse.Error($"您的注册申请未通过审核，原因：{reason}", 403);

            case 0:
                return ApiResponse.Error("您的账号正在审核中，请耐心等待审核结果通知", 403);

            case 2:
                return ApiResponse.Error("您的账号已被禁用，如有疑问请联系客服", 403);
        }

        // 套餐到期校验：PackageExpireTime 存储的是到期日本地日期（00:00），加 1 天宽限让到期日当天仍可使用
        if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < ChinaTime.Now)
        {
            var phone = await _configService.GetConfigValue("support_phone");
            var wechat = await _configService.GetConfigValue("support_wechat");
            var contactParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(phone)) contactParts.Add($"客服电话：{phone}");
            if (!string.IsNullOrWhiteSpace(wechat)) contactParts.Add($"客服微信：{wechat}");
            var contact = contactParts.Count > 0 ? $"，请联系客服续费（{string.Join("，", contactParts)}）" : "，请联系客服续费";
            return ApiResponse.Error($"您的套餐已于 {tenant.PackageExpireTime.Value:yyyy-MM-dd} 到期{contact}", 410);
        }

        var token = GenerateToken(tenantUser, tenant);
        var permissions = await _roleService.GetUserPermissions(tenantUser.Id);
        var package = await _db.Packages.FindAsync(tenant.PackageId);

        return ApiResponse.Success(new TenantLoginResponse
        {
            Token = token,
            User = new TenantUserInfo
            {
                Id = tenantUser.Id,
                TenantId = tenantUser.TenantId,
                Username = tenantUser.Username,
                RealName = tenantUser.RealName,
                Phone = tenantUser.Phone,
                Email = tenantUser.Email,
                TenantName = tenant.TenantName,
                RoleId = tenantUser.RoleId,
                Permissions = permissions,
                PackageId = tenant.PackageId,
                PackageName = package?.Name ?? string.Empty
            }
        }, "登录成功");
    }

    public async Task<List<object>> GetTenantMenus(long tenantId, long? tenantUserId = null)
    {
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null) return new List<object>();

        var permissions = tenantUserId.HasValue
            ? await _roleService.GetUserPermissions(tenantUserId.Value)
            : new List<string>();

        var features = await _db.PackageFeatures
            .Where(pf => pf.PackageId == tenant.PackageId)
            .Select(pf => pf.FeatureCode)
            .ToListAsync();
        var featureSet = features.ToHashSet();

        // Load all visible permissions (type=0 menu, type=2 feature toggle)
        var allPermissions = await _db.TenantPermissions
            .Where(p => (p.Type == 0 || p.Type == 2) && p.Status == 1 && p.Visible == 1)
            .OrderBy(p => p.Sort)
            .ToListAsync();

        // Build parent → children lookup
        var childrenMap = allPermissions
            .GroupBy(p => p.ParentId)
            .ToDictionary(g => g.Key, g => g.ToList());

        // Recursively build menu tree
        List<Dictionary<string, object?>> BuildChildren(long parentId)
        {
            if (!childrenMap.TryGetValue(parentId, out var items))
                return new List<Dictionary<string, object?>>();

            var result = new List<Dictionary<string, object?>>();
            foreach (var item in items)
            {
                // Permission check: user must have {code}:view
                if (!permissions.Contains($"{item.Code}:view"))
                    continue;

                // Feature code check: if bound to a feature, package must include it
                if (!string.IsNullOrEmpty(item.FeatureCode) && !featureSet.Contains(item.FeatureCode))
                    continue;

                var menuItem = new Dictionary<string, object?>
                {
                    ["name"] = item.Name,
                    ["path"] = item.Path,
                    ["icon"] = item.Icon,
                };

                var subItems = BuildChildren(item.Id);
                if (subItems.Count > 0)
                    menuItem["children"] = subItems;

                result.Add(menuItem);
            }
            return result;
        }

        var menus = new List<object>
        {
            new Dictionary<string, object?>
            {
                ["name"] = "首页",
                ["path"] = "/dashboard",
                ["icon"] = "HomeFilled"
            }
        };
        menus.AddRange(BuildChildren(0));

        return menus;
    }

    public async Task<TenantUserInfo?> GetProfile(long tenantUserId)
    {
        var tenantUser = await _db.TenantUsers.FindAsync(tenantUserId);
        if (tenantUser == null || tenantUser.Status == 0) return null;

        var tenant = await _db.Tenants.FindAsync(tenantUser.TenantId);
        var permissions = await _roleService.GetUserPermissions(tenantUserId);
        var package = tenant != null ? await _db.Packages.FindAsync(tenant.PackageId) : null;

        return new TenantUserInfo
        {
            Id = tenantUser.Id,
            TenantId = tenantUser.TenantId,
            Username = tenantUser.Username,
            RealName = tenantUser.RealName,
            Phone = tenantUser.Phone,
            Email = tenantUser.Email,
            TenantName = tenant?.TenantName ?? "",
            RoleId = tenantUser.RoleId,
            Permissions = permissions,
            PackageId = tenant?.PackageId ?? 0,
            PackageName = package?.Name ?? ""
        };
    }

    public async Task<ApiResponse> UpdateProfile(long tenantUserId, UpdateTenantProfileRequest request)
    {
        var tenantUser = await _db.TenantUsers.FindAsync(tenantUserId);
        if (tenantUser == null)
            return ApiResponse.Error("用户不存在", 404);

        tenantUser.RealName = request.RealName;
        tenantUser.Phone = request.Phone;
        tenantUser.Email = request.Email;
        tenantUser.UpdateTime = ChinaTime.Now;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "修改成功");
    }

    public async Task<ApiResponse> ChangePassword(long tenantUserId, ChangePasswordRequest request)
    {
        var tenantUser = await _db.TenantUsers.FindAsync(tenantUserId);
        if (tenantUser == null)
            return ApiResponse.Error("用户不存在", 404);

        if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, tenantUser.Password))
            return ApiResponse.Error("旧密码错误", 400);

        if (request.NewPassword != request.ConfirmPassword)
            return ApiResponse.Error("两次密码不一致", 400);

        tenantUser.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        tenantUser.UpdateTime = ChinaTime.Now;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "密码修改成功");
    }

    private string GenerateToken(TenantUser tenantUser, Models.Tenant tenant)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, tenantUser.Id.ToString()),
            new(ClaimTypes.Name, tenantUser.Username),
            new("user_type", "tenant"),
            new("tenant_id", tenantUser.TenantId.ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: ChinaTime.Now.AddHours(12),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
