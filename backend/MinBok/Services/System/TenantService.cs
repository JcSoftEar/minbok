using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;
using MinBok.Services.System;

namespace MinBok.Services.System;

public class TenantService
{
    private readonly AppDbContext _db;
    private readonly PackagePermissionService _packagePermissionService;
    private readonly TenantPermService _tenantPermService;

    public TenantService(AppDbContext db, PackagePermissionService packagePermissionService, TenantPermService tenantPermService)
    {
        _db = db;
        _packagePermissionService = packagePermissionService;
        _tenantPermService = tenantPermService;
    }

    public async Task<ApiResponse> GetList(TenantQuery query)
    {
        var q = _db.Tenants.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Name))
            q = q.Where(t => t.TenantName.Contains(query.Name));
        if (!string.IsNullOrWhiteSpace(query.TenantCode))
            q = q.Where(t => t.TenantCode.Contains(query.TenantCode));
        if (!string.IsNullOrWhiteSpace(query.ContactName))
            q = q.Where(t => t.ContactName.Contains(query.ContactName));

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(t => t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        // Load related data in batch to avoid N+1
        var packageIds = list.Select(t => t.PackageId == 0 ? 1 : t.PackageId).Distinct().ToList();
        var packages = await _db.Packages.Where(p => packageIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, p => p.Name);
        var features = await _db.PackageFeatures.Where(pf => packageIds.Contains(pf.PackageId))
            .GroupBy(pf => pf.PackageId)
            .ToDictionaryAsync(g => g.Key, g => g.Select(pf => pf.FeatureCode).ToHashSet());

        var result = list.Select(t =>
        {
            var effectivePkgId = t.PackageId == 0 ? 1 : t.PackageId;
            var pkgFeatures = features.GetValueOrDefault(effectivePkgId) ?? new HashSet<string>();
            return new
            {
                t.Id,
                t.TenantName,
                t.TenantCode,
                t.ContactName,
                t.ContactPhone,
                t.PackageId,
                PackageName = packages.GetValueOrDefault(effectivePkgId) ?? "未设置",
                t.PackageExpireTime,
                t.IndustryType,
                t.StaffLimit,
                t.StoreLimit,
                t.MonthOrderLimit,
                t.SmsBalance,
                HasSchedule = pkgFeatures.Contains("feature:scheduling"),
                HasMember = pkgFeatures.Contains("feature:member"),
                HasCard = pkgFeatures.Contains("feature:card"),
                HasMarketing = pkgFeatures.Contains("feature:marketing"),
                HasReport = pkgFeatures.Contains("feature:report_basic") || pkgFeatures.Contains("feature:report_advanced"),
                HasMultiStore = pkgFeatures.Contains("feature:multi-store"),
                t.Status,
                t.CreateTime,
                t.UpdateTime
            };
        }).ToList();

        return ApiResponse.SuccessWithTotal(result, total);
    }

    public async Task<ApiResponse> Create(CreateTenantRequest request)
    {
        // Auto-generate tenant code if not provided
        var tenantCode = request.TenantCode;
        if (string.IsNullOrWhiteSpace(tenantCode))
        {
            tenantCode = await GenerateNextTenantCode();
        }
        else
        {
            // Check uniqueness against all records (including potential soft-deleted)
            if (await _db.Tenants.AnyAsync(t => t.TenantCode == tenantCode))
                return ApiResponse.Error($"租户编码「{tenantCode}」已存在", 400);
        }

        var tenant = new Models.Tenant
        {
            TenantName = request.TenantName,
            TenantCode = tenantCode,
            ContactName = request.ContactName,
            ContactPhone = request.ContactPhone,
            IndustryType = request.IndustryType,
            Status = 1,
            CreateTime = ChinaTime.Now
        };

        if (request.PackageId.HasValue)
        {
            tenant.PackageId = request.PackageId.Value;
            tenant.PackageExpireTime = request.PackageExpireTime;
        }

        // 按套餐类型应用默认功能配置（免费版仅预约功能，付费版开启排班/报表）
        ApplyPackageDefaults(tenant);

        _db.Tenants.Add(tenant);
        await _db.SaveChangesAsync();

        // Auto-create tenant admin user with tenantCode@minbok + random 12-char password
        var adminUsername = $"{tenantCode}@minbok";
        var adminPassword = GenerateRandomPassword(12);

        var adminUser = new TenantUser
        {
            TenantId = tenant.Id,
            Username = adminUsername,
            Password = BCrypt.Net.BCrypt.HashPassword(adminPassword),
            RealName = string.IsNullOrWhiteSpace(request.ContactName) ? "管理员" : request.ContactName,
            Phone = request.ContactPhone,
            Email = request.Email,
            Status = 1,
            CreateTime = ChinaTime.Now
        };

        _db.TenantUsers.Add(adminUser);
        await _db.SaveChangesAsync();

        // Create default roles for the tenant
        var managerRole = new TenantRole
        {
            TenantId = tenant.Id,
            Name = "店长",
            Description = "系统默认角色，拥有套餐内全部权限",
            Status = 1,
            IsSystem = true,
            CreateTime = ChinaTime.Now
        };
        _db.TenantRoles.Add(managerRole);

        var staffRole = new TenantRole
        {
            TenantId = tenant.Id,
            Name = "员工",
            Description = "系统默认角色，无默认权限",
            Status = 1,
            IsSystem = true,
            CreateTime = ChinaTime.Now
        };
        _db.TenantRoles.Add(staffRole);
        await _db.SaveChangesAsync();

        // Copy all package permissions to 店长 role
        var effectivePackageId = tenant.PackageId == 0 ? 1 : tenant.PackageId;
        var packageCodes = await _packagePermissionService.GetAllowedCodes(effectivePackageId);
        foreach (var code in packageCodes)
        {
            _db.TenantRolePermissions.Add(new TenantRolePermission
            {
                RoleId = managerRole.Id,
                PermissionCode = code
            });
        }
        await _db.SaveChangesAsync();

        // Copy all package permissions to tenant_perm for tenant admin
        await _tenantPermService.CopyFromPackage(tenant.Id, effectivePackageId);

        return ApiResponse.Success(new { tenant.Id, tenant.TenantCode, AdminUsername = adminUsername, AdminPassword = adminPassword }, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateTenantRequest request)
    {
        var tenant = await _db.Tenants.FindAsync(id);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        tenant.TenantName = request.TenantName ?? tenant.TenantName;
        tenant.TenantCode = request.TenantCode ?? tenant.TenantCode;
        tenant.ContactName = request.ContactName ?? tenant.ContactName;
        tenant.ContactPhone = request.ContactPhone ?? tenant.ContactPhone;
        tenant.Status = (sbyte)request.Status;
        if (request.PackageId.HasValue)
            tenant.PackageId = request.PackageId.Value;
        if (request.PackageExpireTime.HasValue)
            tenant.PackageExpireTime = request.PackageExpireTime;

        // 功能配置（从套餐复制，可独立调整）
        if (request.StaffLimit.HasValue)
            tenant.StaffLimit = request.StaffLimit.Value;
        if (request.StoreLimit.HasValue)
            tenant.StoreLimit = request.StoreLimit.Value;
        if (request.MonthOrderLimit.HasValue)
            tenant.MonthOrderLimit = request.MonthOrderLimit.Value;
        if (request.SmsBalance.HasValue)
            tenant.SmsBalance = request.SmsBalance.Value;

        tenant.UpdateTime = ChinaTime.Now;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenant = await _db.Tenants.FindAsync(id);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        _db.Tenants.Remove(tenant);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }

    private async Task<string> GenerateNextTenantCode()
    {
        var maxCode = await _db.Tenants
            .OrderByDescending(t => t.TenantCode)
            .Select(t => t.TenantCode)
            .FirstOrDefaultAsync();

        if (string.IsNullOrEmpty(maxCode) || maxCode.Length != 5 || !int.TryParse(maxCode, out var num))
            return "00001";

        return (num + 1).ToString("D5");
    }

    /// <summary>
    /// 按套餐类型应用默认数值上限。功能开关已转为权限编码，由套餐-权限绑定表管理。
    /// </summary>
    private static void ApplyPackageDefaults(Models.Tenant tenant)
    {
        if (tenant.PackageId == 0)
        {
            // 免费版
            tenant.StaffLimit = 0;
            tenant.StoreLimit = 1;
            tenant.MonthOrderLimit = 0;
            tenant.SmsBalance = 0;
        }
        else
        {
            // 付费版
            tenant.StaffLimit = 10;
            tenant.StoreLimit = 1;
        }
    }

    private static string GenerateRandomPassword(int length)
    {
        const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string lower = "abcdefghijklmnopqrstuvwxyz";
        const string digits = "0123456789";
        const string all = upper + lower + digits;

        var random = new Random();
        var password = new char[length];

        password[0] = upper[random.Next(upper.Length)];
        password[1] = lower[random.Next(lower.Length)];
        password[2] = digits[random.Next(digits.Length)];

        for (int i = 3; i < length; i++)
            password[i] = all[random.Next(all.Length)];

        // Shuffle
        for (int i = password.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (password[i], password[j]) = (password[j], password[i]);
        }

        return new string(password);
    }
}
