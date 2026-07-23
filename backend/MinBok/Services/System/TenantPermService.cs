using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services.System;

public class TenantPermService
{
    private readonly AppDbContext _db;
    private readonly TenantPermissionService _tenantPermissionService;

    // Feature code → module name mapping
    // PackagePermission feature codes may differ from the actual module name in biz_tenant_permission
    private static readonly Dictionary<string, string> FeatureToModule = new(StringComparer.OrdinalIgnoreCase)
    {
        ["booking"] = "reservation",
        ["scheduling"] = "schedule",
        ["report_basic"] = "report",
        ["report_advanced"] = "report",
    };

    public TenantPermService(AppDbContext db, TenantPermissionService tenantPermissionService)
    {
        _db = db;
        _tenantPermissionService = tenantPermissionService;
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
                    CreateTime = ChinaTime.Now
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

        // 1. 获取套餐绑定的 feature codes
        var featureCodes = await _db.PackagePermissions
            .Where(pp => pp.PackageId == packageId)
            .Select(pp => pp.PermissionCode)
            .ToListAsync();

        // 2. 从 feature:xxx 提取模块名（通过映射表转换），兼容非 feature 码
        var modules = new List<string>();
        var directCodes = new List<string>();
        foreach (var code in featureCodes)
        {
            if (code.StartsWith("feature:"))
            {
                var featureKey = code["feature:".Length..];
                // 优先使用映射表，找不到则直接用 feature 名作为模块名
                var module = FeatureToModule.GetValueOrDefault(featureKey, featureKey);
                // 跳过没有对应模块的 feature（如 client_miniapp, api）
                modules.Add(module);
            }
            else
                directCodes.Add(code);
        }

        // 3. 从权限目录查询该模块下所有操作权限 code
        var moduleCodes = modules.Count > 0
            ? await _tenantPermissionService.GetCodesByModules(modules)
            : new List<string>();

        // 4. 合并所有权限 code
        var allCodes = new HashSet<string>();
        foreach (var c in moduleCodes) allCodes.Add(c);
        foreach (var c in directCodes) allCodes.Add(c);

        // 5. 先清理旧权限，再写入新权限（事务）
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var existing = await _db.TenantPerms
                .Where(tp => tp.TenantId == tenantId)
                .ToListAsync();
            _db.TenantPerms.RemoveRange(existing);

            foreach (var code in allCodes)
            {
                _db.TenantPerms.Add(new TenantPerm
                {
                    TenantId = tenantId,
                    PermissionCode = code,
                    CreateTime = ChinaTime.Now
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
}
