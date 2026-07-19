using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services.System;

public class TenantPermService
{
    private readonly AppDbContext _db;

    public TenantPermService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<string>> GetByTenantId(long tenantId)
    {
        return await _db.TenantPerms
            .Where(tp => tp.TenantId == tenantId)
            .Select(tp => tp.PermissionCode)
            .ToListAsync();
    }

    public async Task SetPermissions(long tenantId, List<string> codes)
    {
        // Validate tenant exists
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            throw new InvalidOperationException("租户不存在");

        // Validate permission codes against catalog
        var validCodes = await _db.TenantPermissions.Select(p => p.Code).ToListAsync();
        var invalidCodes = codes.Except(validCodes).ToList();
        if (invalidCodes.Count > 0)
            throw new InvalidOperationException($"包含无效权限码：{string.Join(", ", invalidCodes)}");

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var existing = await _db.TenantPerms
                .Where(tp => tp.TenantId == tenantId)
                .ToListAsync();
            _db.TenantPerms.RemoveRange(existing);

            foreach (var code in (codes ?? new List<string>()).Distinct())
            {
                _db.TenantPerms.Add(new TenantPerm
                {
                    TenantId = tenantId,
                    PermissionCode = code,
                    CreateTime = DateTime.UtcNow
                });
            }

            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task CopyFromPackage(long tenantId, long packageId)
    {
        var package = await _db.Packages.FindAsync(packageId);
        if (package == null)
            throw new InvalidOperationException("套餐不存在");

        var codes = await _db.PackagePermissions
            .Where(pp => pp.PackageId == packageId)
            .Select(pp => pp.PermissionCode)
            .ToListAsync();

        await SetPermissions(tenantId, codes);
    }
}
