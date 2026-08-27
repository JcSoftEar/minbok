using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Services.System;
using MinBok.Models;
using MinBok.Controllers.System;

namespace MinBok.Controllers.Tenant;

[ApiController]
[Route("api/v1/tenant/settings")]
[Authorize]
public class TenantSettingsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TenantPermService _tenantPermService;
    private readonly TenantContext _tenantContext;
    private readonly ConfigService _configService;

    public TenantSettingsController(AppDbContext db, TenantPermService tenantPermService, TenantContext tenantContext, ConfigService configService)
    {
        _db = db;
        _tenantPermService = tenantPermService;
        _tenantContext = tenantContext;
        _configService = configService;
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
            tenant.BookingDomain,
            tenant.Theme,
            DefaultBookingDomain = await _configService.GetConfigValue("default_booking_domain"),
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

        // 预约端域名：允许清空（传空字符串时清除），需包含 http:// 或 https:// 前缀
        if (request.BookingDomain != null)
        {
            var domain = request.BookingDomain.Trim().TrimEnd('/');
            if (!string.IsNullOrEmpty(domain) &&
                !domain.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !domain.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return ApiResponse.Error("预约端域名需以 http:// 或 https:// 开头", 400);
            }
            tenant.BookingDomain = string.IsNullOrEmpty(domain) ? null : domain;
        }

        // 主题模板
        if (request.Theme != null)
            tenant.Theme = request.Theme;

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

    /// <summary>
    /// 根据行业类型重新初始化默认服务分类和项目（会清空已有数据）
    /// </summary>
    [HttpPost("reinitialize-services")]
    public async Task<ApiResponse> ReinitializeServices()
    {
        var tenantId = _tenantContext.GetRequiredTenantId();
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        // 清空现有服务项目和分类
        var existingItems = await _db.ServiceItems.Where(si => si.TenantId == tenantId).ToListAsync();
        _db.ServiceItems.RemoveRange(existingItems);
        var existingCategories = await _db.ServiceCategories.Where(sc => sc.TenantId == tenantId).ToListAsync();
        _db.ServiceCategories.RemoveRange(existingCategories);
        await _db.SaveChangesAsync();

        // 根据行业类型重新创建默认服务
        var defaults = AuthController.GetDefaultServicesByIndustry(tenant.IndustryType);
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

        return ApiResponse.Success(null, "服务分类和项目已根据行业类型重新初始化");
    }
}

public class UpdateTenantSettingsRequest
{
    public string? TenantName { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    /// <summary>预约端 H5 域名，传空字符串清除，传 null 不修改</summary>
    public string? BookingDomain { get; set; }
    /// <summary>C端主题模板（emerald/blue/coral/violet）</summary>
    public string? Theme { get; set; }
}

public class UpgradePackageRequest
{
    public long PackageId { get; set; }
    public DateTime? ExpireTime { get; set; }
}