using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.System;

public class TenantService
{
    private readonly AppDbContext _db;

    public TenantService(AppDbContext db)
    {
        _db = db;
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

        return ApiResponse.SuccessWithTotal(list, total);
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
            CreateTime = DateTime.UtcNow
        };

        if (request.PackageId.HasValue)
        {
            tenant.PackageId = request.PackageId.Value;
            tenant.PackageExpireTime = request.PackageExpireTime;
        }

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
            CreateTime = DateTime.UtcNow
        };

        _db.TenantUsers.Add(adminUser);
        await _db.SaveChangesAsync();

        // Create default roles for the tenant
        var managerRole = new TenantRole
        {
            TenantId = tenant.Id,
            Name = "店长",
            Description = "系统默认角色，拥有服务管理相关权限",
            Status = 1,
            IsSystem = true,
            CreateTime = DateTime.UtcNow
        };
        _db.TenantRoles.Add(managerRole);

        var staffRole = new TenantRole
        {
            TenantId = tenant.Id,
            Name = "员工",
            Description = "系统默认角色，无默认权限",
            Status = 1,
            IsSystem = true,
            CreateTime = DateTime.UtcNow
        };
        _db.TenantRoles.Add(staffRole);
        await _db.SaveChangesAsync();

        // Assign service management permissions to 店长
        var servicePermissions = new[]
        {
            "category:view", "category:create", "category:edit", "category:delete",
            "service:view", "service:create", "service:edit", "service:delete",
            "staff:view", "staff:create", "staff:edit", "staff:delete",
            "schedule:view", "schedule:create", "schedule:edit", "schedule:delete"
        };
        foreach (var code in servicePermissions)
        {
            _db.TenantRolePermissions.Add(new TenantRolePermission
            {
                RoleId = managerRole.Id,
                PermissionCode = code
            });
        }
        await _db.SaveChangesAsync();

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
        tenant.Status = request.Status;
        if (request.PackageId.HasValue)
            tenant.PackageId = request.PackageId.Value;
        if (request.PackageExpireTime.HasValue)
            tenant.PackageExpireTime = request.PackageExpireTime;
        tenant.UpdateTime = DateTime.UtcNow;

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
