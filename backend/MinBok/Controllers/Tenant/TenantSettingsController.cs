using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.Tenant;

[ApiController]
[Route("api/v1/tenant/settings")]
[Authorize]
public class TenantSettingsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TenantPermService _tenantPermService;
    private readonly TenantContext _tenantContext;

    public TenantSettingsController(AppDbContext db, TenantPermService tenantPermService, TenantContext tenantContext)
    {
        _db = db;
        _tenantPermService = tenantPermService;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    public async Task<ApiResponse> Get()
    {
        var tenantId = _tenantContext.GetRequiredTenantId();
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        var package = await _db.Packages.FindAsync(tenant.PackageId);

        return ApiResponse.Success(new
        {
            tenant.Id,
            tenant.TenantName,
            tenant.ContactName,
            tenant.ContactPhone,
            tenant.IndustryType,
            tenant.PackageId,
            PackageName = package?.Name ?? "未设置",
            PackageLevel = package != null ? (int)package.Level : 0,
            tenant.PackageExpireTime,
            tenant.StaffLimit,
            tenant.StoreLimit,
            tenant.MonthOrderLimit,
            tenant.SmsBalance,
            tenant.CreateTime
        });
    }

    [HttpPut]
    public async Task<ApiResponse> Update([FromBody] UpdateTenantSettingsRequest request)
    {
        var tenantId = _tenantContext.GetRequiredTenantId();
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        if (!string.IsNullOrWhiteSpace(request.TenantName))
            tenant.TenantName = request.TenantName;
        if (!string.IsNullOrWhiteSpace(request.ContactName))
            tenant.ContactName = request.ContactName;
        if (!string.IsNullOrWhiteSpace(request.ContactPhone))
            tenant.ContactPhone = request.ContactPhone;

        tenant.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "保存成功");
    }

    [HttpPost("upgrade")]
    public async Task<ApiResponse> Upgrade([FromBody] UpgradePackageRequest request)
    {
        var tenantId = _tenantContext.GetRequiredTenantId();
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        var newPackage = await _db.Packages.FindAsync(request.PackageId);
        if (newPackage == null)
            return ApiResponse.Error("套餐不存在", 404);

        if (newPackage.Id <= tenant.PackageId)
            return ApiResponse.Error("只能升级到更高等级的套餐", 400);

        if (request.ExpireTime.HasValue && request.ExpireTime.Value <= ChinaTime.Now)
            return ApiResponse.Error("到期时间必须晚于当前时间", 400);

        using var tx = await _db.Database.BeginTransactionAsync();

        try
        {
            tenant.PackageId = newPackage.Id;
            tenant.PackageExpireTime = request.ExpireTime;
            tenant.StaffLimit = newPackage.MaxStaff;
            tenant.StoreLimit = newPackage.MaxStores;
            tenant.UpdateTime = ChinaTime.Now;
            await _db.SaveChangesAsync();

            // Sync permissions for admin
            await _tenantPermService.CopyFromPackage(tenantId, newPackage.Id);

            // Sync permissions for built-in roles (店长)
            var managerRole = await _db.TenantRoles
                .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.IsSystem && r.Name == "店长");
            if (managerRole != null)
            {
                var packageCodes = await _db.PackagePermissions
                    .Where(pp => pp.PackageId == newPackage.Id)
                    .Select(pp => pp.PermissionCode)
                    .ToListAsync();

                var existing = await _db.TenantRolePermissions
                    .Where(rp => rp.RoleId == managerRole.Id)
                    .ToListAsync();
                _db.TenantRolePermissions.RemoveRange(existing);

                foreach (var code in packageCodes)
                {
                    _db.TenantRolePermissions.Add(new Models.TenantRolePermission
                    {
                        RoleId = managerRole.Id,
                        PermissionCode = code
                    });
                }
                await _db.SaveChangesAsync();
            }

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }

        return ApiResponse.Success(null, "升级成功");
    }
}

public class UpdateTenantSettingsRequest
{
    public string? TenantName { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
}

public class UpgradePackageRequest
{
    public long PackageId { get; set; }
    public DateTime? ExpireTime { get; set; }
}