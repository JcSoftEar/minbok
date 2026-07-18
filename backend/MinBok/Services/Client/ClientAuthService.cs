using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Client;

public class ClientAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly TenantContext _tenantContext;

    public ClientAuthService(AppDbContext db, IConfiguration config, TenantContext tenantContext)
    {
        _db = db;
        _config = config;
        _tenantContext = tenantContext;
    }

    public async Task<ApiResponse> SendSmsCode(SendSmsCodeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Phone) || request.Phone.Length != 11)
            return ApiResponse.Error("手机号格式不正确", 400);

        var code = "1234";
        Console.WriteLine($"[SMS Mock] 发送验证码到 {request.Phone}：{code}");

        return ApiResponse.Success(null, "验证码已发送");
    }

    public async Task<ApiResponse> Login(ClientLoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Phone) || request.Phone.Length != 11)
            return ApiResponse.Error("手机号格式不正确", 400);

        if (request.Code != "1234")
            return ApiResponse.Error("验证码错误", 400);

        if (!_tenantContext.HasTenant)
            return ApiResponse.Error("请由商家小程序码进入", 400);

        var tenantId = _tenantContext.TenantId!.Value;

        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null || tenant.Status == 0)
            return ApiResponse.Error("租户不存在或已停用", 400);

        if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < DateTime.Now)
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
                CreateTime = DateTime.UtcNow,
                LastLoginTime = DateTime.UtcNow
            };
            _db.Customers.Add(customer);
        }
        else
        {
            customer.LastLoginTime = DateTime.UtcNow;
            customer.UpdateTime = DateTime.UtcNow;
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
        var customer = await _db.Customers.FindAsync(clientId);
        if (customer == null)
            return ApiResponse.Error("用户不存在", 404);

        return ApiResponse.Success(ToInfo(customer));
    }

    public async Task<ApiResponse> UpdateProfile(long clientId, UpdateClientProfileRequest request)
    {
        var customer = await _db.Customers.FindAsync(clientId);
        if (customer == null)
            return ApiResponse.Error("用户不存在", 404);

        if (!string.IsNullOrWhiteSpace(request.Name))
            customer.Name = request.Name;
        if (request.Avatar != null)
            customer.Avatar = request.Avatar;
        if (request.Gender.HasValue)
            customer.Gender = request.Gender.Value;
        customer.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(ToInfo(customer), "修改成功");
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
            expires: DateTime.UtcNow.AddDays(30),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
