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

    public AuthController(
        AuthService authService,
        TenantAuthService tenantAuthService,
        UserService userService,
        AppDbContext db,
        IMemoryCache cache,
        IConfiguration config)
    {
        _authService = authService;
        _tenantAuthService = tenantAuthService;
        _userService = userService;
        _db = db;
        _cache = cache;
        _config = config;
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

        // Check phone uniqueness
        if (await _db.TenantUsers.AnyAsync(u => u.Phone == request.Phone))
            return ApiResponse.Error("该手机号已注册，请直接登录", 409);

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
            Status = 1,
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

        // Generate JWT
        var token = GenerateTenantToken(tenantUser, tenant);

        // Increment rate limit
        _cache.Set(ipKey, ipCount + 1, TimeSpan.FromHours(1));

        return ApiResponse.Success(new RegisterResponse
        {
            Token = token,
            ExpiresIn = 30 * 24 * 60 * 60,
            User = new RegisterUserInfo
            {
                Id = tenantUser.Id,
                Username = tenantUser.Username,
                RealName = tenantUser.RealName,
                Phone = MaskPhone(tenantUser.Phone ?? "")
            },
            Tenant = new RegisterTenantInfo
            {
                Id = tenant.Id,
                Name = tenant.TenantName,
                Plan = planName,
                Status = "active"
            }
        }, "注册成功");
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
