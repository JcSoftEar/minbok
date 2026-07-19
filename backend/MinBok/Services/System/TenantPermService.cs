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
        var existing = await _db.TenantPerms
            .Where(tp => tp.TenantId == tenantId)
            .ToListAsync();
        _db.TenantPerms.RemoveRange(existing);

        foreach (var code in codes.Distinct())
        {
            _db.TenantPerms.Add(new TenantPerm
            {
                TenantId = tenantId,
                PermissionCode = code,
                CreateTime = DateTime.UtcNow
            });
        }
        await _db.SaveChangesAsync();
    }

    public async Task CopyFromPackage(long tenantId, long packageId)
    {
        var codes = await _db.PackagePermissions
            .Where(pp => pp.PackageId == packageId)
            .Select(pp => pp.PermissionCode)
            .ToListAsync();

        await SetPermissions(tenantId, codes);
    }
}