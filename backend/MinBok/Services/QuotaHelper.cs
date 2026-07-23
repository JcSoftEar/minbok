using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;

namespace MinBok.Services;

public class QuotaHelper
{
    private readonly AppDbContext _db;

    public QuotaHelper(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse?> CheckQuota(string quotaKey, long tenantId)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId);
        if (tenant?.PackageId == null) return null;
        var pkg = await _db.Packages.FirstOrDefaultAsync(p => p.Id == tenant.PackageId);
        if (pkg == null) return null;

        int limit = quotaKey switch
        {
            "max_staff" => pkg.MaxStaff,
            "max_stores" => pkg.MaxStores,
            "max_services" => pkg.MaxServices,
            _ => -1
        };

        if (limit == -1) return null;

        int currentCount = quotaKey switch
        {
            "max_staff" => await _db.Staff.CountAsync(s => s.TenantId == tenantId),
            "max_stores" => await _db.Stores.CountAsync(s => s.TenantId == tenantId),
            "max_services" => await _db.ServiceItems.CountAsync(i => i.TenantId == tenantId),
            _ => 0
        };

        if (currentCount >= limit)
            return ApiResponse.Error($"已达套餐上限（{limit}），请升级套餐", 403);
        return null;
    }
}