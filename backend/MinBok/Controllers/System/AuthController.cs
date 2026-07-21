using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;
using MinBok.Services.System;
using MinBok.Services.Tenant;
using MinBok.Services.Notification;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly TenantAuthService _tenantAuthService;
    private readonly UserService _userService;
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _config;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        AuthService authService,
        TenantAuthService tenantAuthService,
        UserService userService,
        AppDbContext db,
        IMemoryCache cache,
        IConfiguration config,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _tenantAuthService = tenantAuthService;
        _userService = userService;
        _db = db;
        _cache = cache;
        _config = config;
        _logger = logger;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ApiResponse> Login([FromBody] LoginRequest request)
    {
        return await _authService.Login(request);
    }

    [HttpPost("tenant-login")]
    [AllowAnonymous]
    public async Task<ApiResponse> TenantLogin([FromBody] TenantLoginRequest request)
    {
        return await _tenantAuthService.Login(request);
    }

    [HttpPost("logout")]
    public ApiResponse Logout()
    {
        return ApiResponse.Success(null, "退出成功");
    }

    [HttpGet("menus")]
    public async Task<ApiResponse> GetMenus()
    {
        if (IsTenantUser())
        {
            var tenantId = GetTenantId();
            var tenantUserId = GetUserId();
            var menus = await _tenantAuthService.GetTenantMenus(tenantId, tenantUserId);
            return ApiResponse.Success(menus);
        }

        var userId = GetUserId();
        var adminMenus = await _authService.GetCurrentUserMenus(userId);
        return ApiResponse.Success(adminMenus);
    }

    [HttpGet("profile")]
    public async Task<ApiResponse> GetProfile()
    {
        if (IsTenantUser())
        {
            var tenantUserId = GetUserId();
            var user = await _tenantAuthService.GetProfile(tenantUserId);
            if (user == null)
                return ApiResponse.Error("用户不存在", 404);
            return ApiResponse.Success(user);
        }

        var userId = GetUserId();
        var adminUser = await _authService.GetCurrentUser(userId);
        if (adminUser == null)
            return ApiResponse.Error("用户不存在", 404);
        return ApiResponse.Success(adminUser);
    }

    [HttpPut("profile")]
    public async Task<ApiResponse> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        if (IsTenantUser())
        {
            var tenantUserId = GetUserId();
            var tenantRequest = new UpdateTenantProfileRequest
            {
                RealName = request.Nickname,
                Phone = request.Phone,
                Email = request.Email
            };
            return await _tenantAuthService.UpdateProfile(tenantUserId, tenantRequest);
        }

        var userId = GetUserId();
        return await _userService.UpdateProfile(userId, request);
    }

    [HttpPut("password")]
    public async Task<ApiResponse> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (IsTenantUser())
        {
            var tenantUserId = GetUserId();
            return await _tenantAuthService.ChangePassword(tenantUserId, request);
        }

        var userId = GetUserId();
        return await _userService.ChangePassword(userId, request);
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ApiResponse> Register([FromBody] RegisterRequest request)
    {
        // Rate limit: same IP 5 times per hour
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var ipKey = $"rate:register:ip:{ip}";
        if (_cache.TryGetValue(ipKey, out int ipCount) && ipCount >= 5)
            return ApiResponse.Error("操作太频繁，请稍后再试", 429);

        // Validate input
        if (string.IsNullOrWhiteSpace(request.Username) || request.Username.Length < 2 || request.Username.Length > 20)
            return ApiResponse.Error("用户名长度 2-20 个字符", 422);
        if (string.IsNullOrWhiteSpace(request.RealName) || request.RealName.Length < 2 || request.RealName.Length > 20)
            return ApiResponse.Error("姓名长度 2-20 个字符", 422);
        if (!Regex.IsMatch(request.Phone, @"^1[3-9]\d{9}$"))
            return ApiResponse.Error("请输入正确的手机号", 422);
        if (request.Password.Length < 6 || request.Password.Length > 20)
            return ApiResponse.Error("密码长度 6-20 位", 422);
        if (!Regex.IsMatch(request.Password, @"[a-zA-Z]") || !Regex.IsMatch(request.Password, @"\d"))
            return ApiResponse.Error("密码需含字母和数字", 422);

        // Check phone uniqueness - handle re-registration for rejected tenants
        if (await _db.TenantUsers.AnyAsync(u => u.Phone == request.Phone))
        {
            var existingTenant = await _db.Tenants
                .Where(t => t.ContactPhone == request.Phone)
                .FirstOrDefaultAsync();

            if (existingTenant != null)
            {
                if (existingTenant.Status == 1)
                    return ApiResponse.Error("该账号已开通，请直接登录", 409);
                if (existingTenant.Status == 0)
                    return ApiResponse.Error("该账号正在审核中，请耐心等待", 409);
                if (existingTenant.Status == 2)
                    return ApiResponse.Error("该账号已被禁用，无法重新注册", 409);

                // Status == -1 (rejected): allow re-registration, overwrite old
                // Mark old approval records as logically deleted by creating new ones
                // Update tenant info with new submission
                var existingUser = await _db.TenantUsers
                    .FirstOrDefaultAsync(u => u.TenantId == existingTenant.Id && u.Phone == request.Phone);

                if (existingUser != null)
                {
                    existingUser.Username = request.Username;
                    existingUser.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);
                    existingUser.RealName = request.RealName;
                    existingUser.Phone = request.Phone;
                    existingUser.UpdateTime = ChinaTime.Now;
                }

                existingTenant.TenantName = $"{request.RealName}的店铺";
                existingTenant.ContactName = request.RealName;
                existingTenant.ContactPhone = request.Phone;
                existingTenant.Status = 0;
                existingTenant.ApproverId = null;
                existingTenant.ApprovalTime = null;
                existingTenant.UpdateTime = ChinaTime.Now;

                await _db.SaveChangesAsync();

                // Notify admin about new registration
                _ = NotifyAdminNewRegistrationAsync(existingTenant);

                // Increment rate limit
                _cache.Set(ipKey, ipCount + 1, TimeSpan.FromHours(1));

                return ApiResponse.Success(new RegisterPendingResponse
                {
                    Status = "pending",
                    Message = "注册申请已重新提交，请等待审核结果通知",
                    TenantName = existingTenant.TenantName,
                    ContactName = existingTenant.ContactName,
                    ContactPhone = existingTenant.ContactPhone,
                }, "注册申请已重新提交");
            }
        }

        // Check username uniqueness
        if (await _db.TenantUsers.AnyAsync(u => u.Username == request.Username))
            return ApiResponse.Error("用户名已被占用", 409);

        // Generate tenant code
        var maxCode = await _db.Tenants
            .OrderByDescending(t => t.TenantCode)
            .Select(t => t.TenantCode)
            .FirstOrDefaultAsync();
        var tenantCode = "00001";
        if (!string.IsNullOrEmpty(maxCode) && maxCode.Length == 5 && int.TryParse(maxCode, out var num))
            tenantCode = (num + 1).ToString("D5");

        // Determine package ID from request
        long packageId = 1; // Default to free
        string planName = "free";
        var planMap = new Dictionary<string, (long id, string name)>
        {
            { "free", (1, "free") },
            { "basic", (2, "basic") },
            { "standard", (3, "standard") },
            { "business", (4, "business") },
            { "enterprise", (5, "enterprise") }
        };
        if (!string.IsNullOrEmpty(request.Plan) && planMap.TryGetValue(request.Plan.ToLower(), out var plan))
        {
            packageId = plan.id;
            planName = plan.name;
        }

        // Get package limits
        var pkg = await _db.Packages.FindAsync(packageId);
        int staffLimit = pkg?.MaxStaff ?? 10;
        int storeLimit = pkg?.MaxStores ?? 1;

        var tenant = new Models.Tenant
        {
            TenantName = $"{request.RealName}的店铺",
            TenantCode = tenantCode,
            ContactName = request.RealName,
            ContactPhone = request.Phone,
            PackageId = packageId,
            Status = 0, // Pending approval
            StaffLimit = staffLimit,
            StoreLimit = storeLimit,
            MonthOrderLimit = 0,
            SmsBalance = 0,
            CreateTime = ChinaTime.Now
        };

        _db.Tenants.Add(tenant);
        await _db.SaveChangesAsync();

        // Create tenant admin user
        var tenantUser = new TenantUser
        {
            TenantId = tenant.Id,
            Username = request.Username,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            RealName = request.RealName,
            Phone = request.Phone,
            Status = 1,
            CreateTime = ChinaTime.Now
        };
        _db.TenantUsers.Add(tenantUser);
        await _db.SaveChangesAsync();

        // Create default roles (店长, 员工)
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

        // Assign manager role to the admin user
        tenantUser.RoleId = managerRole.Id;

        // Copy package permissions to 店长 role
        var packageCodes = await _db.PackagePermissions
            .Where(pp => pp.PackageId == packageId)
            .Select(pp => pp.PermissionCode)
            .ToListAsync();

        foreach (var code in packageCodes)
        {
            _db.TenantRolePermissions.Add(new TenantRolePermission
            {
                RoleId = managerRole.Id,
                PermissionCode = code
            });
        }

        // Copy package permissions to tenant_perm
        foreach (var code in packageCodes)
        {
            if (!await _db.TenantPerms.AnyAsync(tp => tp.TenantId == tenant.Id && tp.PermissionCode == code))
            {
                _db.TenantPerms.Add(new TenantPerm
                {
                    TenantId = tenant.Id,
                    PermissionCode = code
                });
            }
        }
        await _db.SaveChangesAsync();

        // Increment rate limit
        _cache.Set(ipKey, ipCount + 1, TimeSpan.FromHours(1));

        // Notify admin about new registration
        _ = NotifyAdminNewRegistrationAsync(tenant);

        return ApiResponse.Success(new RegisterPendingResponse
        {
            Status = "pending",
            Message = "注册申请已提交，请等待审核结果通知",
            TenantName = tenant.TenantName,
            ContactName = tenant.ContactName,
            ContactPhone = tenant.ContactPhone,
        }, "注册申请已提交，请等待审核结果通知");
    }

    private async Task NotifyAdminNewRegistrationAsync(Models.Tenant tenant)
    {
        try
        {
            var configService = HttpContext.RequestServices.GetRequiredService<Services.System.ConfigService>();
            
            // Check if admin notification is enabled
            var notifyAdminEnabled = await configService.GetConfigValue("approval_notify_admin");
            if (notifyAdminEnabled != "true") return;

            var notifyService = HttpContext.RequestServices.GetRequiredService<Services.Notification.SiteNotificationService>();
            await notifyService.NotifyNewRegistration(
                tenant.TenantName,
                tenant.ContactName,
                tenant.ContactPhone,
                tenant.Id);

            // Check if DingTalk is enabled
            var dingtalkEnabled = await configService.GetConfigValue("dingtalk_webhook_enabled");
            if (dingtalkEnabled == "true")
            {
                // Send DingTalk webhook
                var dingtalk = HttpContext.RequestServices.GetRequiredService<Services.Notification.DingTalkWebhookSender>();
                var body = $"### 新租户注册申请\n\n" +
                    $"- **商户名称**：{tenant.TenantName}\n" +
                    $"- **联系人**：{tenant.ContactName}\n" +
                    $"- **联系电话**：{tenant.ContactPhone}\n" +
                    $"- **注册时间**：{ChinaTime.Now:yyyy-MM-dd HH:mm}\n" +
                    $"- **状态**：待审批\n\n" +
                    $"请前往管理后台 → 租户审批 进行处理。";

                await dingtalk.SendAsync(new Services.Notification.NotificationMessage
                {
                    To = "",
                    Title = "新租户注册通知",
                    Body = body,
                    Channel = 4,
                    TenantId = tenant.Id,
                    ApprovalId = 0,
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "发送新租户注册通知失败, TenantId={TenantId}", tenant.Id);
        }
    }

    [HttpGet("check-phone")]
    [AllowAnonymous]
    public async Task<ApiResponse> CheckPhone([FromQuery] string phone)
    {
        if (string.IsNullOrEmpty(phone) || !Regex.IsMatch(phone, @"^1[3-9]\d{9}$"))
            return ApiResponse.Success(new { exists = false });

        var exists = await _db.TenantUsers.AnyAsync(u => u.Phone == phone);
        return ApiResponse.Success(new { exists });
    }

    [HttpGet("check-username")]
    [AllowAnonymous]
    public async Task<ApiResponse> CheckUsername([FromQuery] string username)
    {
        if (string.IsNullOrEmpty(username))
            return ApiResponse.Success(new { exists = false });

        var exists = await _db.TenantUsers.AnyAsync(u => u.Username == username);
        return ApiResponse.Success(new { exists });
    }

    private static string MaskPhone(string phone)
    {
        if (string.IsNullOrEmpty(phone) || phone.Length != 11)
            return phone;
        return phone[..3] + "****" + phone[^4..];
    }

    private string GenerateTenantToken(TenantUser tenantUser, Models.Tenant tenant)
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
            expires: ChinaTime.Now.AddDays(30),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private bool IsTenantUser()
    {
        return User.FindFirst("user_type")?.Value == "tenant";
    }

    private long GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return long.Parse(claim?.Value ?? "0");
    }

    private long GetTenantId()
    {
        var claim = User.FindFirst("tenant_id");
        return long.Parse(claim?.Value ?? "0");
    }
}
