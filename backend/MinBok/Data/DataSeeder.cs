using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services;

public class DataSeeder
{
    private readonly AppDbContext _db;

    // Fixed IDs for seed permissions (must match AppDbContext.SeedData)
    private const long TenantSystemId = 46;

    private static readonly Permission[] SeedPermissions =
    {
        new() { Id = TenantSystemId, ParentId = 0, Name = "租户系统", Code = "tenant", Type = 0, Path = "/tenant", Component = "Layout", Icon = "Avatar", Sort = 7, Visible = 1, CreateTime = Now },
    };

    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public DataSeeder(AppDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync()
    {
        await SeedPermissionsAsync();
        await FixExistingPermissionsAsync();
        await EnsureRolePermissionsAsync();
    }

    /// <summary>
    /// Insert new seed permissions that don't exist yet (upsert by ID)
    /// </summary>
    private async Task SeedPermissionsAsync()
    {
        foreach (var perm in SeedPermissions)
        {
            var existing = await _db.Permissions.FindAsync(perm.Id);
            if (existing == null)
            {
                _db.Permissions.Add(perm);
            }
            else
            {
                // Update fields if already exists
                existing.Name = perm.Name;
                existing.Code = perm.Code;
                existing.Type = perm.Type;
                existing.Path = perm.Path;
                existing.Component = perm.Component;
                existing.Icon = perm.Icon;
                existing.Sort = perm.Sort;
                existing.Visible = perm.Visible;
            }
        }
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Move tenant-related permissions under "租户系统" if not already
    /// </summary>
    private async Task FixExistingPermissionsAsync()
    {
        var idsToFix = new[] { 28L, 36L, 41L }; // 租户管理, 租户用户管理, 门店管理
        foreach (var id in idsToFix)
        {
            var perm = await _db.Permissions.FindAsync(id);
            if (perm != null && perm.ParentId != TenantSystemId)
            {
                perm.ParentId = TenantSystemId;
            }
        }

        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Ensure super_admin role has all permissions up to the latest ID
    /// </summary>
    private async Task EnsureRolePermissionsAsync()
    {
        var maxExistingId = await _db.RolePermissions
            .Where(rp => rp.RoleId == 1)
            .MaxAsync(rp => (long?)rp.PermissionId) ?? 0;

        // Find any permission IDs > maxExistingId that the role doesn't have
        var missingIds = await _db.Permissions
            .Where(p => p.Id > maxExistingId)
            .Select(p => p.Id)
            .ToListAsync();

        if (missingIds.Count == 0) return;

        var maxRpId = await _db.RolePermissions.MaxAsync(rp => (long?)rp.Id) ?? 0;

        var newRolePerms = missingIds.Select((permId, i) => new RolePermission
        {
            Id = maxRpId + i + 1,
            RoleId = 1,
            PermissionId = permId
        }).ToList();

        _db.RolePermissions.AddRange(newRolePerms);
        await _db.SaveChangesAsync();
    }
}
