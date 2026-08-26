using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using System.Threading;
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
    private static readonly SemaphoreSlim _rateLimitLock = new(1, 1);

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
        // Rate limit: same IP 5 times per hour (atomic check+increment)
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var ipKey = $"rate:register:ip:{ip}";
        await _rateLimitLock.WaitAsync();
        try
        {
            if (_cache.TryGetValue(ipKey, out int ipCount) && ipCount >= 5)
                return ApiResponse.Error("操作太频繁，请稍后再试", 429);
            _cache.Set(ipKey, ipCount + 1, TimeSpan.FromHours(1));
        }
        finally
        {
            _rateLimitLock.Release();
        }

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

        if (!string.IsNullOrEmpty(request.StoreName) && (request.StoreName.Length < 2 || request.StoreName.Length > 50))
            return ApiResponse.Error("门店名称长度 2-50 个字符", 422);
        if (!Enum.IsDefined(request.IndustryType))
            return ApiResponse.Error("无效的行业类型", 422);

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

                // Status == -1 (rejected): allow re-registration
                var existingUser = await _db.TenantUsers
                    .FirstOrDefaultAsync(u => u.TenantId == existingTenant.Id && u.Phone == request.Phone);

                if (existingUser != null)
                {
                    // Check if new username is taken by another user
                    if (existingUser.Username != request.Username)
                    {
                        var usernameTaken = await _db.TenantUsers
                            .AnyAsync(u => u.Username == request.Username && u.Id != existingUser.Id);
                        if (usernameTaken)
                            return ApiResponse.Error("用户名已被占用", 422);
                    }

                    existingUser.Username = request.Username;
                    existingUser.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);
                    existingUser.RealName = request.RealName;
                    existingUser.Phone = request.Phone;
                    existingUser.UpdateTime = ChinaTime.Now;
                }

                existingTenant.TenantName = request.StoreName ?? request.RealName;
                existingTenant.ContactName = request.RealName;
                existingTenant.ContactPhone = request.Phone;
                existingTenant.IndustryType = request.IndustryType;
                existingTenant.Status = 0;
                existingTenant.ApproverId = null;
                existingTenant.ApprovalTime = null;
                existingTenant.UpdateTime = ChinaTime.Now;

                await _db.SaveChangesAsync();

                // Notify admin about new registration
                var reRegConfigService = HttpContext.RequestServices.GetRequiredService<ConfigService>();
                var reRegSiteNotificationService = HttpContext.RequestServices.GetRequiredService<SiteNotificationService>();
                var reRegDingtalkSender = HttpContext.RequestServices.GetRequiredService<DingTalkWebhookSender>();
                _ = NotifyAdminNewRegistrationAsync(existingTenant, reRegConfigService, reRegSiteNotificationService, reRegDingtalkSender);

                return ApiResponse.Success(new RegisterPendingResponse
                {
                    Status = "pending",
                    Message = "注册申请已重新提交，请等待审核结果通知",
                    TenantName = existingTenant.TenantName,
                    ContactName = existingTenant.ContactName,
                    ContactPhone = existingTenant.ContactPhone,
                    StoreName = request.StoreName,
                    IndustryType = request.IndustryType,
                }, "注册申请已重新提交");
            }
        }

        // Check username uniqueness
        if (await _db.TenantUsers.AnyAsync(u => u.Username == request.Username))
            return ApiResponse.Error("用户名已被占用", 409);

        // Generate tenant code with uniqueness retry
        var maxCode = await _db.Tenants
            .OrderByDescending(t => t.TenantCode)
            .Select(t => t.TenantCode)
            .FirstOrDefaultAsync();
        var tenantCode = "00001";
        if (!string.IsNullOrEmpty(maxCode) && maxCode.Length == 5 && int.TryParse(maxCode, out var num))
            tenantCode = (num + 1).ToString("D5");
        int maxRetries = 10;
        for (int i = 0; i < maxRetries; i++)
        {
            if (!await _db.Tenants.AnyAsync(t => t.TenantCode == tenantCode))
                break;
            if (int.TryParse(tenantCode, out var retryNum))
                tenantCode = (retryNum + 1).ToString("D5");
        }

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

        using var tx = await _db.Database.BeginTransactionAsync();

        var tenant = new Models.Tenant
        {
            TenantName = request.StoreName ?? request.RealName,
            TenantCode = tenantCode,
            ContactName = request.RealName,
            ContactPhone = request.Phone,
            IndustryType = request.IndustryType,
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

        // Assign admin user to 店长 role
        tenantUser.RoleId = managerRole.Id;
        await _db.SaveChangesAsync();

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

        // Create default store
        var store = new Store
        {
            TenantId = tenant.Id,
            StoreName = request.StoreName ?? request.RealName,
            ContactName = request.RealName,
            ContactPhone = request.StorePhone ?? request.Phone,
            Address = request.StoreAddress,
            BusinessHours = request.BusinessHours ?? "09:00-21:00",
            Status = 1
        };
        _db.Stores.Add(store);
        await _db.SaveChangesAsync();

        // Create default service categories and items based on industry type
        await CreateDefaultServicesAsync(tenant.Id, request.IndustryType);

        await tx.CommitAsync();

        // Resolve services for notification while HttpContext is still valid
        var configService = HttpContext.RequestServices.GetRequiredService<ConfigService>();
        var siteNotificationService = HttpContext.RequestServices.GetRequiredService<SiteNotificationService>();
        var dingtalkSender = HttpContext.RequestServices.GetRequiredService<DingTalkWebhookSender>();
        _ = NotifyAdminNewRegistrationAsync(tenant, configService, siteNotificationService, dingtalkSender);

        return ApiResponse.Success(new RegisterPendingResponse
        {
            Status = "pending",
            Message = "注册申请已提交，请等待审核结果通知",
            TenantName = tenant.TenantName,
            ContactName = tenant.ContactName,
            ContactPhone = tenant.ContactPhone,
            StoreName = request.StoreName,
            IndustryType = request.IndustryType,
        }, "注册申请已提交，请等待审核结果通知");
    }

    private async Task CreateDefaultServicesAsync(long tenantId, IndustryType industryType)
    {
        var defaults = GetDefaultServicesByIndustry(industryType);

        // Batch save all categories first
        var categoryList = new List<(ServiceCategory Category, List<(string Name, int Duration, decimal Price)> Items)>();
        foreach (var (catName, catSort, items) in defaults)
        {
            var category = new ServiceCategory
            {
                TenantId = tenantId,
                Name = catName,
                Sort = catSort
            };
            _db.ServiceCategories.Add(category);
            categoryList.Add((category, items));
        }
        await _db.SaveChangesAsync();

        // Batch save all items
        foreach (var (category, items) in categoryList)
        {
            foreach (var (itemName, duration, price) in items)
            {
                _db.ServiceItems.Add(new ServiceItem
                {
                    TenantId = tenantId,
                    CategoryId = category.Id,
                    Name = itemName,
                    Duration = duration,
                    Price = price,
                    Status = 1
                });
            }
        }
        await _db.SaveChangesAsync();
    }

    internal static List<(string Name, int Sort, List<(string Name, int Duration, decimal Price)> Items)>
        GetDefaultServicesByIndustry(IndustryType industryType)
    {
        return industryType switch
        {
            IndustryType.BeautyHair => new()
            {
                ("剪发", 1, new() { ("普通剪发", 30, 38), ("精剪", 45, 68) }),
                ("烫发", 2, new() { ("冷烫", 120, 168), ("热烫", 150, 268) }),
                ("染发", 3, new() { ("普通染发", 90, 128), ("挑染", 120, 198) }),
                ("护理", 4, new() { ("基础护理", 30, 58), ("深层护理", 60, 128) }),
                ("美容", 5, new() { ("面部清洁", 40, 88), ("补水保湿", 60, 158) })
            },
            IndustryType.Education => new()
            {
                ("一对一", 1, new() { ("一对一辅导", 60, 200) }),
                ("小班课", 2, new() { ("小班教学", 90, 80) }),
                ("兴趣班", 3, new() { ("兴趣课程", 120, 60) })
            },
            IndustryType.Fitness => new()
            {
                ("私教", 1, new() { ("私教课", 60, 300) }),
                ("团课", 2, new() { ("团课", 60, 50) }),
                ("体验", 3, new() { ("体验课", 30, 0) })
            },
            IndustryType.Medical => new()
            {
                ("问诊", 1, new() { ("普通门诊", 15, 25), ("专家门诊", 20, 50) }),
                ("检查", 2, new() { ("常规检查", 30, 80) }),
                ("治疗", 3, new() { ("基础治疗", 30, 100) })
            },
            IndustryType.PetService => new()
            {
                ("美容", 1, new() { ("洗澡", 60, 80), ("造型", 90, 120) }),
                ("医疗", 2, new() { ("疫苗", 15, 80), ("体检", 30, 60) }),
                ("寄养", 3, new() { ("日托", 480, 50) })
            },
            IndustryType.Photography => new()
            {
                ("写真", 1, new() { ("个人写真", 120, 399) }),
                ("证件照", 2, new() { ("证件照", 20, 30) }),
                ("合影", 3, new() { ("合影", 30, 80) })
            },
            IndustryType.AutoService => new()
            {
                ("洗车", 1, new() { ("普通洗车", 20, 30), ("精洗", 40, 60) }),
                ("保养", 2, new() { ("小保养", 60, 200) }),
                ("维修", 3, new() { ("故障检测", 30, 50) })
            },
            IndustryType.Housekeeping => new()
            {
                ("日常保洁", 1, new() { ("日常保洁", 120, 80) }),
                ("深度清洁", 2, new() { ("深度清洁", 180, 150) }),
                ("维修", 3, new() { ("上门维修", 60, 50) })
            },
            _ => new()
            {
                ("默认服务", 1, new() { ("咨询服务", 30, 0) })
            }
        };
    }

    private async Task NotifyAdminNewRegistrationAsync(
        Models.Tenant tenant,
        ConfigService configService,
        SiteNotificationService siteNotificationService,
        DingTalkWebhookSender dingtalkSender)
    {
        try
        {
            // Check if admin notification is enabled
            var notifyAdminEnabled = await configService.GetConfigValue("approval_notify_admin");
            if (notifyAdminEnabled != "true") return;

            await siteNotificationService.NotifyNewRegistration(
                tenant.TenantName,
                tenant.ContactName,
                tenant.ContactPhone,
                tenant.Id);

            // Check if DingTalk is enabled
            var dingtalkEnabled = await configService.GetConfigValue("dingtalk_webhook_enabled");
            if (dingtalkEnabled == "true")
            {
                // Send DingTalk webhook
                var body = $"### 新租户注册申请\n\n" +
                    $"- **商户名称**：{tenant.TenantName}\n" +
                    $"- **联系人**：{tenant.ContactName}\n" +
                    $"- **联系电话**：{tenant.ContactPhone}\n" +
                    $"- **注册时间**：{ChinaTime.Now:yyyy-MM-dd HH:mm}\n" +
                    $"- **状态**：待审批\n\n" +
                    $"请前往管理后台 → 租户审批 进行处理。";

                await dingtalkSender.SendAsync(new Services.Notification.NotificationMessage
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
