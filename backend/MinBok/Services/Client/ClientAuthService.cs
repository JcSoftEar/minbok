using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;
using MinBok.Services.System;
using BCrypt.Net;

namespace MinBok.Services.Client;

public class ClientAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly TenantContext _tenantContext;
    private readonly WechatNotifyService _wechatNotify;
    private readonly IHostEnvironment _env;
    private readonly RedisService _redis;
    private readonly ILogger<ClientAuthService> _logger;

    public ClientAuthService(AppDbContext db, IConfiguration config, TenantContext tenantContext, WechatNotifyService wechatNotify, IHostEnvironment env, RedisService redis, ILogger<ClientAuthService> logger)
    {
        _db = db;
        _config = config;
        _tenantContext = tenantContext;
        _wechatNotify = wechatNotify;
        _env = env;
        _redis = redis;
        _logger = logger;
    }

    public async Task<ApiResponse> SendSmsCode(SendSmsCodeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Phone) || request.Phone.Length != 11)
            return ApiResponse.Error("手机号格式不正确", 400);

        if (!_tenantContext.HasTenant)
            return ApiResponse.Error("请由商家小程序码进入", 400);

        var tenantId = _tenantContext.TenantId!.Value;

        try
        {
            // 60秒防刷（原子操作，避免 TOCTOU）
            var sendKey = $"sms:send:{tenantId}:{request.Phone}";
            var locked = await _redis.SetNxAsync(sendKey, "1", TimeSpan.FromSeconds(60));
            if (!locked)
                return ApiResponse.Error("请60秒后再试", 400);

            var code = "888888";
            var codeKey = $"sms:code:{tenantId}:{request.Phone}";
            await _redis.SetAsync(codeKey, code, TimeSpan.FromMinutes(5));

            _logger.LogInformation("[SMS Mock] 发送验证码到 {Phone}：{Code}", request.Phone, code);

            return ApiResponse.Success(null, "验证码已发送");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Redis 发送验证码失败，Phone: {Phone}", request.Phone);
            return ApiResponse.Error("系统繁忙，请稍后重试", 500);
        }
    }

    public async Task<ApiResponse> VerifySmsCode(string phone, string code)
    {
        if (!_tenantContext.HasTenant)
            return ApiResponse.Error("请由商家小程序码进入", 400);

        var tenantId = _tenantContext.TenantId!.Value;

        try
        {
            var codeKey = $"sms:code:{tenantId}:{phone}";
            var stored = await _redis.GetAsync(codeKey);
            if (string.IsNullOrEmpty(stored))
                return ApiResponse.Error("验证码已过期，请重新获取", 400);

            if (stored != code)
                return ApiResponse.Error("验证码错误", 400);

            await _redis.DeleteAsync(codeKey);
            return ApiResponse.Success(null, "验证码验证通过");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Redis 验证码校验失败，Phone: {Phone}", phone);
            return ApiResponse.Error("系统繁忙，请稍后重试", 500);
        }
    }

    public async Task<ApiResponse> Login(ClientLoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Phone) || request.Phone.Length != 11)
            return ApiResponse.Error("手机号格式不正确", 400);

        var verifyResult = await VerifySmsCode(request.Phone, request.Code);
        if (verifyResult.Code != 200)
            return verifyResult;

        if (!_tenantContext.HasTenant)
            return ApiResponse.Error("请由商家小程序码进入", 400);

        var tenantId = _tenantContext.TenantId!.Value;

        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null || tenant.Status == 0)
            return ApiResponse.Error("租户不存在或已停用", 400);

        if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < ChinaTime.Now)
            return ApiResponse.Error($"商家套餐已于 {tenant.PackageExpireTime.Value:yyyy-MM-dd} 到期", 410);

        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Phone == request.Phone);

        if (customer == null)
        {
            customer = new Customer
            {
                TenantId = tenantId,
                Name = $"用户{request.Phone[^4..]}",
                Phone = request.Phone,
                CreateTime = ChinaTime.Now,
                LastLoginTime = ChinaTime.Now
            };
            _db.Customers.Add(customer);
        }
        else
        {
            customer.LastLoginTime = ChinaTime.Now;
            customer.UpdateTime = ChinaTime.Now;
        }

        await _db.SaveChangesAsync();

        var token = GenerateToken(customer, tenant);

        return ApiResponse.Success(new ClientLoginResponse
        {
            Token = token,
            Customer = ToInfo(customer)
        }, "登录成功");
    }

    public async Task<ApiResponse> WechatLogin(string code)
    {
        if (!_tenantContext.HasTenant)
            return ApiResponse.Error("请由商家小程序码进入", 400);

        var tenantId = _tenantContext.TenantId!.Value;

        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null || tenant.Status == 0)
            return ApiResponse.Error("租户不存在或已停用", 400);

        if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < ChinaTime.Now)
            return ApiResponse.Error($"商家套餐已于 {tenant.PackageExpireTime.Value:yyyy-MM-dd} 到期", 410);

        string? openId;
        if (_config.GetValue<bool>("WeChat:MockEnabled") && _env.IsDevelopment())
        {
            // 开发环境 mock：用 code 前缀 + 固定后缀模拟 openid
            openId = $"mock_openid_{code[..Math.Min(code.Length, 8)]}";
        }
        else
        {
            openId = await _wechatNotify.GetOpenIdByCodeAsync(code);
            if (string.IsNullOrEmpty(openId))
                return ApiResponse.Error("微信登录失败，请重试", 400);
        }

        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.OpenId == openId);

        if (customer == null)
        {
            customer = new Customer
            {
                TenantId = tenantId,
                Name = $"微信用户_{openId[..Math.Min(openId.Length, 8)]}",
                Phone = "",
                OpenId = openId,
                CreateTime = ChinaTime.Now,
                LastLoginTime = ChinaTime.Now
            };
            _db.Customers.Add(customer);
        }
        else
        {
            customer.LastLoginTime = ChinaTime.Now;
            customer.UpdateTime = ChinaTime.Now;
        }

        await _db.SaveChangesAsync();

        var token = GenerateToken(customer, tenant);

        return ApiResponse.Success(new ClientLoginResponse
        {
            Token = token,
            Customer = ToInfo(customer)
        }, "登录成功");
    }

    public async Task<ApiResponse> GetProfile(long clientId)
    {
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.Id == clientId && c.TenantId == _tenantContext.TenantId);
        if (customer == null)
            return ApiResponse.Error("用户不存在", 404);

        return ApiResponse.Success(ToInfo(customer));
    }

    public async Task<ApiResponse> UpdateProfile(long clientId, UpdateClientProfileRequest request)
    {
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.Id == clientId && c.TenantId == _tenantContext.TenantId);
        if (customer == null)
            return ApiResponse.Error("用户不存在", 404);

        if (!string.IsNullOrWhiteSpace(request.Name))
            customer.Name = request.Name;
        if (request.Avatar != null)
            customer.Avatar = request.Avatar;
        if (request.Gender.HasValue)
            customer.Gender = request.Gender.Value;
        customer.UpdateTime = ChinaTime.Now;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(ToInfo(customer), "修改成功");
    }

    public async Task<ApiResponse> PasswordLogin(PasswordLoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Phone) || request.Phone.Length != 11)
            return ApiResponse.Error("手机号格式不正确", 400);

        if (!_tenantContext.HasTenant)
            return ApiResponse.Error("请由商家小程序码进入", 400);

        var tenantId = _tenantContext.TenantId!.Value;

        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null || tenant.Status == 0)
            return ApiResponse.Error("租户不存在或已停用", 400);

        if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < ChinaTime.Now)
            return ApiResponse.Error($"商家套餐已于 {tenant.PackageExpireTime.Value:yyyy-MM-dd} 到期", 410);

        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Phone == request.Phone);

        if (customer == null)
            return ApiResponse.Error("账号不存在，请先注册", 400);

        if (string.IsNullOrEmpty(customer.PasswordHash))
            return ApiResponse.Error("未设置密码，请使用验证码登录或微信登录", 400);

        if (!BCrypt.Net.BCrypt.Verify(request.Password, customer.PasswordHash))
            return ApiResponse.Error("密码错误", 400);

        customer.LastLoginTime = ChinaTime.Now;
        customer.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();

        var token = GenerateToken(customer, tenant);
        return ApiResponse.Success(new ClientLoginResponse
        {
            Token = token,
            Customer = ToInfo(customer)
        }, "登录成功");
    }

    public async Task<ApiResponse> SetPassword(long clientId, SetPasswordRequest request)
    {
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.Id == clientId && c.TenantId == _tenantContext.TenantId);
        if (customer == null)
            return ApiResponse.Error("用户不存在", 404);

        customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        customer.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "密码设置成功");
    }

    public async Task<ApiResponse> ResetPassword(ResetPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Phone) || request.Phone.Length != 11)
            return ApiResponse.Error("手机号格式不正确", 400);

        var verifyResult = await VerifySmsCode(request.Phone, request.Code);
        if (verifyResult.Code != 200)
            return verifyResult;

        if (!_tenantContext.HasTenant)
            return ApiResponse.Error("请由商家小程序码进入", 400);

        var tenantId = _tenantContext.TenantId!.Value;
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Phone == request.Phone);

        if (customer == null)
            return ApiResponse.Error("账号不存在", 400);

        customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        customer.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();

        var tenant = await _db.Tenants.FindAsync(tenantId);
        var token = GenerateToken(customer, tenant!);
        return ApiResponse.Success(new ClientLoginResponse
        {
            Token = token,
            Customer = ToInfo(customer)
        }, "密码重置成功");
    }

    /// <summary>生成客户 JWT 并返回客户信息（供 PublicBookingController 预约后自动登录使用）</summary>
    public (string token, CustomerInfo customerInfo) GenerateCustomerToken(Customer customer, Models.Tenant tenant)
    {
        var token = GenerateToken(customer, tenant);
        return (token, ToInfo(customer));
    }

    private static CustomerInfo ToInfo(Customer c) => new()
    {
        Id = c.Id,
        TenantId = c.TenantId,
        Name = c.Name,
        Phone = c.Phone,
        Avatar = c.Avatar,
        Gender = c.Gender,
        LastLoginTime = c.LastLoginTime
    };

    private string GenerateToken(Customer customer, Models.Tenant tenant)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, customer.Id.ToString()),
            new(ClaimTypes.Name, customer.Phone),
            new("user_type", "client"),
            new("tenant_id", customer.TenantId.ToString()),
            new("client_id", customer.Id.ToString()),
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
}
