using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services;

public class DataSeeder
{
    private readonly AppDbContext _db;

    private const long TenantSystemId = 46;

    private static readonly Permission[] SeedPermissions =
    {
        // === 菜单级（Type=0） ===
        new() { Id = 1, ParentId = 0, Name = "系统管理", Code = "system", Type = 0, Path = "/system", Component = "Layout", Icon = "Setting", Sort = 1, Visible = 1, CreateTime = Now },
        new() { Id = 2, ParentId = 1, Name = "用户管理", Code = "system:user", Type = 0, Path = "/system/users", Component = "system/user/index", Icon = "User", Sort = 1, Visible = 1, CreateTime = Now },
        new() { Id = 3, ParentId = 1, Name = "角色管理", Code = "system:role", Type = 0, Path = "/system/roles", Component = "system/role/index", Icon = "Avatar", Sort = 2, Visible = 1, CreateTime = Now },
        new() { Id = 4, ParentId = 1, Name = "权限管理", Code = "system:permission", Type = 0, Path = "/system/permissions", Component = "system/permission/index", Icon = "Lock", Sort = 3, Visible = 1, CreateTime = Now },
        new() { Id = 5, ParentId = 0, Name = "日志管理", Code = "logs", Type = 0, Path = "/logs", Component = "Layout", Icon = "Document", Sort = 2, Visible = 1, CreateTime = Now },
        new() { Id = 6, ParentId = 5, Name = "操作日志", Code = "logs:operation", Type = 0, Path = "/logs/operation", Component = "logs/operation/index", Icon = "Edit", Sort = 1, Visible = 1, CreateTime = Now },
        new() { Id = 7, ParentId = 5, Name = "异常日志", Code = "logs:exception", Type = 0, Path = "/logs/exception", Component = "logs/exception/index", Icon = "Warning", Sort = 2, Visible = 1, CreateTime = Now },
        new() { Id = 8, ParentId = 0, Name = "首页", Code = "dashboard", Type = 0, Path = "/dashboard", Component = "dashboard/index", Icon = "HomeFilled", Sort = 0, Visible = 1, CreateTime = Now },
        new() { Id = 25, ParentId = 1, Name = "系统设置", Code = "system:config", Type = 0, Path = "/system/settings", Component = "system/settings/index", Icon = "Tools", Sort = 4, Visible = 1, CreateTime = Now },
        new() { Id = 28, ParentId = 46, Name = "租户管理", Code = "system:tenant", Type = 0, Path = "/system/tenants", Component = "system/tenant/index", Icon = "Avatar", Sort = 5, Visible = 1, CreateTime = Now },
        new() { Id = 33, ParentId = 46, Name = "套餐管理", Code = "system:package", Type = 0, Path = "/system/packages", Component = "system/package/index", Icon = "ShoppingCart", Sort = 6, Visible = 1, CreateTime = Now },
        new() { Id = 36, ParentId = 46, Name = "租户用户管理", Code = "system:tenant-user", Type = 0, Path = "/system/tenant-users", Component = "system/tenant-user/index", Icon = "User", Sort = 8, Visible = 1, CreateTime = Now },
        new() { Id = 41, ParentId = 46, Name = "门店管理", Code = "system:store", Type = 0, Path = "/system/stores", Component = "system/store/index", Icon = "Shop", Sort = 9, Visible = 1, CreateTime = Now },
        // === 按钮级（Type=1, Visible=0） ===
        new() { Id = 9, ParentId = 2, Name = "查询用户", Code = "system:user:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 10, ParentId = 2, Name = "新增用户", Code = "system:user:add", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 11, ParentId = 2, Name = "编辑用户", Code = "system:user:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = Now },
        new() { Id = 12, ParentId = 2, Name = "删除用户", Code = "system:user:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = Now },
        new() { Id = 13, ParentId = 3, Name = "查询角色", Code = "system:role:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 14, ParentId = 3, Name = "新增角色", Code = "system:role:add", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 15, ParentId = 3, Name = "编辑角色", Code = "system:role:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = Now },
        new() { Id = 16, ParentId = 3, Name = "删除角色", Code = "system:role:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = Now },
        new() { Id = 17, ParentId = 4, Name = "查询权限", Code = "system:permission:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 18, ParentId = 4, Name = "新增权限", Code = "system:permission:add", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 19, ParentId = 4, Name = "编辑权限", Code = "system:permission:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = Now },
        new() { Id = 20, ParentId = 4, Name = "删除权限", Code = "system:permission:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = Now },
        new() { Id = 21, ParentId = 6, Name = "查询操作日志", Code = "logs:operation:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 22, ParentId = 6, Name = "删除操作日志", Code = "logs:operation:delete", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 23, ParentId = 7, Name = "查询异常日志", Code = "logs:exception:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 24, ParentId = 7, Name = "删除异常日志", Code = "logs:exception:delete", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 26, ParentId = 25, Name = "查询系统设置", Code = "system:config:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 27, ParentId = 25, Name = "编辑系统设置", Code = "system:config:edit", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 29, ParentId = 28, Name = "查询租户", Code = "system:tenant:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 30, ParentId = 28, Name = "新增租户", Code = "system:tenant:add", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 31, ParentId = 28, Name = "编辑租户", Code = "system:tenant:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = Now },
        new() { Id = 32, ParentId = 28, Name = "删除租户", Code = "system:tenant:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = Now },
        new() { Id = 34, ParentId = 33, Name = "查询套餐", Code = "system:package:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 35, ParentId = 33, Name = "编辑套餐", Code = "system:package:edit", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 37, ParentId = 36, Name = "查询租户用户", Code = "system:tenant-user:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 38, ParentId = 36, Name = "新增租户用户", Code = "system:tenant-user:add", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 39, ParentId = 36, Name = "编辑租户用户", Code = "system:tenant-user:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = Now },
        new() { Id = 40, ParentId = 36, Name = "删除租户用户", Code = "system:tenant-user:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = Now },
        new() { Id = 42, ParentId = 41, Name = "查询门店", Code = "system:store:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 43, ParentId = 41, Name = "新增门店", Code = "system:store:add", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 44, ParentId = 41, Name = "编辑门店", Code = "system:store:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = Now },
        new() { Id = 45, ParentId = 41, Name = "删除门店", Code = "system:store:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = Now },
        // === 租户相关（来自迁移） ===
        new() { Id = TenantSystemId, ParentId = 0, Name = "租户系统", Code = "tenant", Type = 0, Path = "/tenant", Component = "Layout", Icon = "Avatar", Sort = 7, Visible = 1, CreateTime = Now },
        new() { Id = 47, ParentId = 1, Name = "租户权限目录", Code = "system:tenant-permission", Type = 0, Path = "/system/tenant-permissions", Component = "system/tenant-permission/index", Icon = "Lock", Sort = 10, Visible = 1, CreateTime = Now },
        new() { Id = 48, ParentId = 47, Name = "查询租户权限", Code = "system:tenant-permission:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 49, ParentId = 47, Name = "新增租户权限", Code = "system:tenant-permission:add", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 50, ParentId = 47, Name = "编辑租户权限", Code = "system:tenant-permission:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = Now },
        new() { Id = 51, ParentId = 47, Name = "删除租户权限", Code = "system:tenant-permission:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = Now },
        new() { Id = 52, ParentId = 47, Name = "同步租户权限", Code = "system:tenant-permission:sync", Type = 1, Sort = 4, Visible = 0, CreateTime = Now },
        new() { Id = 53, ParentId = 33, Name = "查询套餐权限", Code = "system:package:permission", Type = 1, Sort = 2, Visible = 0, CreateTime = Now },
        new() { Id = 54, ParentId = 1, Name = "租户审批", Code = "system:tenant-approval", Type = 0, Path = "/system/tenant-approval", Component = "system/tenant-approval/index", Icon = "UserFilled", Sort = 8, Visible = 1, CreateTime = Now },
        new() { Id = 55, ParentId = 54, Name = "查询审批", Code = "system:tenant-approval:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 56, ParentId = 54, Name = "审批处理", Code = "system:tenant-approval:approve", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 57, ParentId = 1, Name = "功能模块管理", Code = "system:feature", Type = 0, Path = "/system/features", Component = "system/feature/index", Icon = "Setting", Sort = 9, Visible = 1, CreateTime = Now },
        new() { Id = 58, ParentId = 57, Name = "查询功能模块", Code = "system:feature:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 59, ParentId = 57, Name = "编辑功能模块", Code = "system:feature:edit", Type = 1, Sort = 1, Visible = 0, CreateTime = Now },
        new() { Id = 60, ParentId = 57, Name = "新增功能模块", Code = "system:feature:add", Type = 1, Sort = 2, Visible = 0, CreateTime = Now },
        new() { Id = 61, ParentId = 57, Name = "删除功能模块", Code = "system:feature:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = Now },
        // === OSS 配置 ===
        new() { Id = 62, ParentId = 1, Name = "对象存储", Code = "system:oss", Type = 0, Path = "/system/oss-config", Component = "system/config/oss", Icon = "Upload", Sort = 11, Visible = 1, CreateTime = Now },
        new() { Id = 63, ParentId = 62, Name = "查询OSS配置", Code = "system:oss:query", Type = 1, Sort = 0, Visible = 0, CreateTime = Now },
        new() { Id = 64, ParentId = 62, Name = "编辑OSS配置", Code = "system:oss:edit", Type = 1, Sort = 1, Visible = 0, CreateTime = Now }
    };

    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public DataSeeder(AppDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync()
    {
        try { await EnsureSystemSeedDataAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] EnsureSystemSeedDataAsync 失败: {ex.Message}"); }
        try { await SeedPermissionsAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] SeedPermissionsAsync 失败: {ex.Message}"); }
        try { await FixExistingPermissionsAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] FixExistingPermissionsAsync 失败: {ex.Message}"); }
        try { await EnsureRolePermissionsAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] EnsureRolePermissionsAsync 失败: {ex.Message}"); }
        try { await EnsureTenantPermissionCatalogAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] EnsureTenantPermissionCatalogAsync 失败: {ex.Message}"); }
        try { await EnsureSeedTenantsAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] EnsureSeedTenantsAsync 失败: {ex.Message}"); }
        try { await EnsureBookingRulePermissionsAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] EnsureBookingRulePermissionsAsync 失败: {ex.Message}"); }
        try { await EnsureBannerPermissionsAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] EnsureBannerPermissionsAsync 失败: {ex.Message}"); }
        try { await EnsureDefaultTenantRolesAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] EnsureDefaultTenantRolesAsync 失败: {ex.Message}"); }
        try { await EnsureDefaultMemberLevelsAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] EnsureDefaultMemberLevelsAsync 失败: {ex.Message}"); }
        try { await EnsureFeatureTogglesAsync(); } catch (Exception ex) { Console.WriteLine($"[DataSeeder] EnsureFeatureTogglesAsync 失败: {ex.Message}"); }
    }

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

    private async Task FixExistingPermissionsAsync()
    {
        var idsToFix = new[] { 28L, 36L, 41L };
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

    private async Task EnsureRolePermissionsAsync()
    {
        var existingPermIds = await _db.RolePermissions
            .Where(rp => rp.RoleId == 1)
            .Select(rp => rp.PermissionId)
            .ToListAsync();

        var missingIds = await _db.Permissions
            .Where(p => !existingPermIds.Contains(p.Id))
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

    /// <summary>
    /// Seed tenant permission catalog, package-permission bindings, and package features
    /// </summary>
    private async Task EnsureTenantPermissionCatalogAsync()
    {
        Console.WriteLine("[DataSeeder] EnsureTenantPermissionCatalogAsync 开始");
        await EnsureTenantPermissionsAsync();
        Console.WriteLine("[DataSeeder] EnsureTenantPermissionsAsync 完成");
        await EnsurePackagePermissionsAsync();
        Console.WriteLine("[DataSeeder] EnsurePackagePermissionsAsync 完成");
        await EnsurePackageFeaturesAsync();
        Console.WriteLine("[DataSeeder] EnsurePackageFeaturesAsync 完成");
    }

    private async Task EnsureTenantPermissionsAsync()
    {
        try
        {
            var seedCatalog = BuildTenantPermissionCatalog();
            Console.WriteLine($"[DataSeeder] EnsureTenantPermissionsAsync: 种子数据={seedCatalog.Count} 条");

            var existingCodes = await _db.TenantPermissions.Select(p => p.Code).ToListAsync();
            Console.WriteLine($"[DataSeeder] EnsureTenantPermissionsAsync: 已有={existingCodes.Count} 条");

            var toAdd = seedCatalog.Where(p => !existingCodes.Contains(p.Code)).ToList();
            Console.WriteLine($"[DataSeeder] EnsureTenantPermissionsAsync: 待新增={toAdd.Count} 条");

            if (toAdd.Count > 0)
            {
                // 先清空所有 ID，让 Snowflake 自动生成，避免与已有数据冲突
                var oldToNew = new Dictionary<long, long>();
                foreach (var item in toAdd)
                {
                    var oldId = item.Id;
                    item.Id = 0;
                    oldToNew[oldId] = 0; // 暂存新 ID 映射
                }

                // 保存所有权限（此时 ParentId 还是老的硬编码值）
                _db.TenantPermissions.AddRange(toAdd);
                await _db.SaveChangesAsync();

                // SaveChangesAsync 后 Snowflake 写入了新 ID，更新映射
                foreach (var item in toAdd)
                {
                    // 找到 item 对应的新 ID（通过 code 匹配，因为 Id 已被改写）
                    foreach (var key in oldToNew.Keys.ToList())
                    {
                        var oldItem = seedCatalog.FirstOrDefault(s => s.Id == key);
                        if (oldItem != null && oldItem.Code == item.Code)
                            oldToNew[key] = item.Id;
                    }
                }

                // 修正子权限的 ParentId：从旧 ID 映射到新 Snowflake ID
                var hasFix = false;
                foreach (var item in toAdd)
                {
                    if (item.ParentId != 0 && oldToNew.TryGetValue(item.ParentId, out var newParentId) && newParentId != 0)
                    {
                        item.ParentId = newParentId;
                        hasFix = true;
                    }
                }

                if (hasFix)
                    await _db.SaveChangesAsync();

                Console.WriteLine($"[DataSeeder] EnsureTenantPermissionsAsync: SaveChangesAsync 写入={toAdd.Count} 行");
            }

            // 清除 customer 模块的 FeatureCode 限制，使其对所有套餐可见
            var updated = await _db.TenantPermissions
                .Where(p => p.Code == "customer" || p.Code.StartsWith("customer:"))
                .Where(p => p.FeatureCode != null)
                .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.FeatureCode, (string?)null));
            if (updated > 0)
                Console.WriteLine($"[DataSeeder] 清除 customer 权限 FeatureCode: {updated} 行");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataSeeder] EnsureTenantPermissionsAsync 异常: {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine($"[DataSeeder] 堆栈: {ex.StackTrace}");
        }
    }

    private async Task EnsurePackagePermissionsAsync()
    {
        try
        {
            var seedBindings = BuildPackagePermissionBindings();
            Console.WriteLine($"[DataSeeder] EnsurePackagePermissionsAsync: 种子数据={seedBindings.Count} 条");

            var existing = await _db.PackagePermissions.ToListAsync();
            Console.WriteLine($"[DataSeeder] EnsurePackagePermissionsAsync: 已有={existing.Count} 条");

            var toAdd = seedBindings
                .Where(b => !existing.Any(e => e.PackageId == b.PackageId && e.PermissionCode == b.PermissionCode))
                .ToList();

            Console.WriteLine($"[DataSeeder] EnsurePackagePermissionsAsync: 待新增={toAdd.Count} 条");

            if (toAdd.Count > 0)
            {
                // 清除硬编码 ID，让 Snowflake 自动生成
                foreach (var item in toAdd)
                    item.Id = 0;
                _db.PackagePermissions.AddRange(toAdd);
                var saved = await _db.SaveChangesAsync();
                Console.WriteLine($"[DataSeeder] EnsurePackagePermissionsAsync: SaveChangesAsync 写入={saved} 行");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataSeeder] EnsurePackagePermissionsAsync 异常: {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine($"[DataSeeder] 堆栈: {ex.StackTrace}");
        }
    }

    private async Task EnsurePackageFeaturesAsync()
    {
        try
        {
            var seedBindings = BuildPackageFeatureBindings();
            Console.WriteLine($"[DataSeeder] EnsurePackageFeaturesAsync: 种子数据={seedBindings.Count} 条");

            var existing = await _db.PackageFeatures.ToListAsync();
            Console.WriteLine($"[DataSeeder] EnsurePackageFeaturesAsync: 已有={existing.Count} 条");

            var toAdd = seedBindings
                .Where(b => !existing.Any(e => e.PackageId == b.PackageId && e.FeatureCode == b.FeatureCode))
                .ToList();

            Console.WriteLine($"[DataSeeder] EnsurePackageFeaturesAsync: 待新增={toAdd.Count} 条");

            if (toAdd.Count > 0)
            {
                _db.PackageFeatures.AddRange(toAdd);
                var saved = await _db.SaveChangesAsync();
                Console.WriteLine($"[DataSeeder] EnsurePackageFeaturesAsync: SaveChangesAsync 写入={saved} 行");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataSeeder] EnsurePackageFeaturesAsync 异常: {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine($"[DataSeeder] 堆栈: {ex.StackTrace}");
        }
    }

    /// <summary>
    /// Backfill missing default tenant roles (店长, 员工) for existing tenants.
    /// 店长角色不补权限，由租户管理员手动分配。
    /// </summary>
    private async Task EnsureDefaultTenantRolesAsync()
    {
        var allTenants = await _db.Tenants.ToListAsync();

        foreach (var tenant in allTenants)
        {
            var existingNames = await _db.TenantRoles
                .Where(r => r.TenantId == tenant.Id)
                .Select(r => r.Name)
                .ToListAsync();

            var hasManager = existingNames.Contains("店长");
            var hasStaff = existingNames.Contains("员工");
            if (hasManager && hasStaff) continue;

            if (!hasManager)
            {
                _db.TenantRoles.Add(new TenantRole
                {
                    TenantId = tenant.Id,
                    Name = "店长",
                    Description = "系统默认角色",
                    Status = 1,
                    IsSystem = true,
                    CreateTime = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();
            }

            if (!hasStaff)
            {
                _db.TenantRoles.Add(new TenantRole
                {
                    TenantId = tenant.Id,
                    Name = "员工",
                    Description = "系统默认角色，无默认权限",
                    Status = 1,
                    IsSystem = true,
                    CreateTime = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();
            }
        }
    }

    /// <summary>
    /// 为 5 个套餐各创建一个演示商户，管理员账号密码统一为 demo_xxx@minbok / 1234qwer。
    /// 包含：默认门店、店长+员工角色、套餐权限同步。
    /// </summary>
    private async Task EnsureSeedTenantsAsync()
    {
        try
        {
            // 校验套餐和权限目录已播种
            var packagesExist = await _db.Packages.AnyAsync();
            var catalogExist = await _db.TenantPermissions.AnyAsync();
            if (!packagesExist || !catalogExist) return;

            var passwordHash = BCrypt.Net.BCrypt.HashPassword("1234qwer");

            var demoConfigs = new[]
            {
                new { PackageId = 1L, Code = "DEMO01", Name = "免费版演示", Username = "demo_free@minbok", StoreName = "免费演示门店", Phone = "13800000001" },
                new { PackageId = 2L, Code = "DEMO02", Name = "基础版演示", Username = "demo_basic@minbok", StoreName = "基础演示门店", Phone = "13800000002" },
                new { PackageId = 3L, Code = "DEMO03", Name = "标准版演示", Username = "demo_std@minbok", StoreName = "标准演示门店", Phone = "13800000003" },
                new { PackageId = 4L, Code = "DEMO04", Name = "商务版演示", Username = "demo_biz@minbok", StoreName = "商务演示门店", Phone = "13800000004" },
                new { PackageId = 5L, Code = "DEMO05", Name = "旗舰版演示", Username = "demo_flagship@minbok", StoreName = "旗舰演示门店", Phone = "13800000005" }
            };

            foreach (var cfg in demoConfigs)
            {
                // 跳过已存在的演示商户
                if (await _db.Tenants.AnyAsync(t => t.TenantCode == cfg.Code)) continue;

                // 1. 创建租户
                var tenant = new Models.Tenant
                {
                    TenantName = cfg.Name,
                    TenantCode = cfg.Code,
                    ContactName = "管理员",
                    ContactPhone = cfg.Phone,
                    PackageId = cfg.PackageId,
                    PackageExpireTime = DateTime.UtcNow.AddYears(10),
                    Status = 1,
                    StaffLimit = 50,
                    StoreLimit = 10,
                    MonthOrderLimit = 0,
                    SmsBalance = 0,
                    CreateTime = ChinaTime.Now
                };
                _db.Tenants.Add(tenant);
                await _db.SaveChangesAsync();

                // 2. 创建管理员用户
                var adminUser = new TenantUser
                {
                    TenantId = tenant.Id,
                    Username = cfg.Username,
                    Password = passwordHash,
                    RealName = "管理员",
                    Phone = cfg.Phone,
                    Status = 1,
                    CreateTime = ChinaTime.Now
                };
                _db.TenantUsers.Add(adminUser);
                await _db.SaveChangesAsync();

                // 3. 创建默认门店
                var store = new Store
                {
                    TenantId = tenant.Id,
                    StoreName = cfg.StoreName,
                    ContactName = "管理员",
                    ContactPhone = cfg.Phone,
                    BusinessHours = "09:00-21:00",
                    Status = 1,
                    CreateTime = ChinaTime.Now
                };
                _db.Stores.Add(store);
                await _db.SaveChangesAsync();

                // 4. 创建默认角色（店长 + 员工）
                var managerRole = new TenantRole
                {
                    TenantId = tenant.Id,
                    Name = "店长",
                    Description = "系统默认角色，拥有套餐内全部权限",
                    Status = 1,
                    IsSystem = true,
                    CreateTime = ChinaTime.Now
                };
                _db.TenantRoles.Add(managerRole);

                var staffRole = new TenantRole
                {
                    TenantId = tenant.Id,
                    Name = "员工",
                    Description = "系统默认角色，无默认权限",
                    Status = 1,
                    IsSystem = true,
                    CreateTime = ChinaTime.Now
                };
                _db.TenantRoles.Add(staffRole);
                await _db.SaveChangesAsync();

                // 5. 管理员 RoleId 留空，标识为租户管理员，权限走 tenant_perm
                // adminUser.RoleId = null — 租户管理员默认无角色，使用 tenant_perm 权限

                // 6. 获取套餐权限码
                var packageCodes = await _db.PackagePermissions
                    .Where(pp => pp.PackageId == cfg.PackageId)
                    .Select(pp => pp.PermissionCode)
                    .ToListAsync();

                // 7. 套餐权限 → 店长角色
                foreach (var code in packageCodes)
                {
                    _db.TenantRolePermissions.Add(new TenantRolePermission
                    {
                        RoleId = managerRole.Id,
                        TenantId = tenant.Id,
                        PermissionCode = code
                    });
                }

                // 8. 套餐权限 → 租户管理员（tenant_perm）
                foreach (var code in packageCodes)
                {
                    _db.TenantPerms.Add(new TenantPerm
                    {
                        TenantId = tenant.Id,
                        PermissionCode = code,
                        CreateTime = ChinaTime.Now
                    });
                }
                await _db.SaveChangesAsync();

                Console.WriteLine($"[DataSeeder] 创建演示商户: {cfg.Name} (TenantId={tenant.Id}, 账号={cfg.Username}, 密码=1234qwer)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataSeeder] EnsureSeedTenantsAsync 异常: {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine($"[DataSeeder] 堆栈: {ex.StackTrace}");
        }
    }

    /// <summary>
    /// 为已有租户补种「预约设置」权限（booking_rule:view/edit）。
    /// 仅给已开通预约功能（拥有 reservation:view）的租户补齐，避免误开通：
    /// 1. 租户管理员（tenant_perm 表）
    /// 2. 系统角色「店长」（tenant_role_permission 表）
    /// </summary>
    private async Task EnsureBookingRulePermissionsAsync()
    {
        try
        {
            // 校验权限码已存在于目录（由 EnsureTenantPermissionsAsync 保证）
            var codesExist = await _db.TenantPermissions
                .AnyAsync(p => p.Code == "booking_rule:view" || p.Code == "booking_rule:edit");
            if (!codesExist) return;

            // 1. 租户管理员：为拥有 reservation:view 的租户补齐 booking_rule 权限
            var adminTenantIds = await _db.TenantPerms
                .Where(tp => tp.PermissionCode == "reservation:view")
                .Select(tp => tp.TenantId)
                .Distinct()
                .ToListAsync();

            foreach (var tenantId in adminTenantIds)
            {
                var existingCodes = await _db.TenantPerms
                    .Where(tp => tp.TenantId == tenantId)
                    .Select(tp => tp.PermissionCode)
                    .ToListAsync();

                foreach (var code in new[] { "booking_rule:view", "booking_rule:edit" })
                {
                    if (existingCodes.Contains(code)) continue;
                    _db.TenantPerms.Add(new TenantPerm
                    {
                        TenantId = tenantId,
                        PermissionCode = code,
                        CreateTime = ChinaTime.Now
                    });
                }
            }

            // 2. 系统角色「店长」：补齐 booking_rule 权限
            var managerRoles = await _db.TenantRoles
                .Where(r => r.IsSystem && r.Name == "店长")
                .ToListAsync();

            foreach (var role in managerRoles)
            {
                var existingCodes = await _db.TenantRolePermissions
                    .Where(rp => rp.RoleId == role.Id)
                    .Select(rp => rp.PermissionCode)
                    .ToListAsync();

                foreach (var code in new[] { "booking_rule:view", "booking_rule:edit" })
                {
                    if (existingCodes.Contains(code)) continue;
                    _db.TenantRolePermissions.Add(new TenantRolePermission
                    {
                        RoleId = role.Id,
                        TenantId = role.TenantId,
                        PermissionCode = code
                    });
                }
            }

            await _db.SaveChangesAsync();
            Console.WriteLine($"[DataSeeder] EnsureBookingRulePermissionsAsync: 管理员租户={adminTenantIds.Count}, 店长角色={managerRoles.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataSeeder] EnsureBookingRulePermissionsAsync 异常: {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine($"[DataSeeder] 堆栈: {ex.StackTrace}");
        }
    }

    private async Task EnsureBannerPermissionsAsync()
    {
        try
        {
            var codesExist = await _db.TenantPermissions.AnyAsync(p => p.Code == "banner:view");
            if (!codesExist) return;

            // 1. 为拥有 reservation:view 的租户管理员补齐 banner 权限
            var adminTenantIds = await _db.TenantPerms
                .Where(tp => tp.PermissionCode == "reservation:view")
                .Select(tp => tp.TenantId)
                .Distinct()
                .ToListAsync();

            foreach (var tenantId in adminTenantIds)
            {
                var existingCodes = await _db.TenantPerms
                    .Where(tp => tp.TenantId == tenantId)
                    .Select(tp => tp.PermissionCode)
                    .ToListAsync();

                foreach (var code in new[] { "banner:view", "banner:create", "banner:edit", "banner:delete" })
                {
                    if (existingCodes.Contains(code)) continue;
                    _db.TenantPerms.Add(new TenantPerm
                    {
                        TenantId = tenantId,
                        PermissionCode = code,
                        CreateTime = ChinaTime.Now
                    });
                }
            }

            // 2. 为「店长」角色补齐 banner 权限
            var managerRoles = await _db.TenantRoles
                .Where(r => r.IsSystem && r.Name == "店长")
                .ToListAsync();

            foreach (var role in managerRoles)
            {
                var existingCodes = await _db.TenantRolePermissions
                    .Where(rp => rp.RoleId == role.Id)
                    .Select(rp => rp.PermissionCode)
                    .ToListAsync();

                foreach (var code in new[] { "banner:view", "banner:create", "banner:edit", "banner:delete" })
                {
                    if (existingCodes.Contains(code)) continue;
                    _db.TenantRolePermissions.Add(new TenantRolePermission
                    {
                        RoleId = role.Id,
                        TenantId = role.TenantId,
                        PermissionCode = code
                    });
                }
            }

            await _db.SaveChangesAsync();
            Console.WriteLine($"[DataSeeder] EnsureBannerPermissionsAsync: 管理员租户={adminTenantIds.Count}, 店长角色={managerRoles.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataSeeder] EnsureBannerPermissionsAsync 异常: {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine($"[DataSeeder] 堆栈: {ex.StackTrace}");
        }
    }

    /// <summary>
    /// 为每个租户补种 4 档默认会员等级（仅当该租户无 level 记录时）。
    /// </summary>
    private async Task EnsureDefaultMemberLevelsAsync()
    {
        var allTenants = await _db.Tenants.ToListAsync();

        foreach (var tenant in allTenants)
        {
            var hasLevel = await _db.MemberLevels.AnyAsync(l => l.TenantId == tenant.Id);
            if (hasLevel) continue;

            var defaults = new[]
            {
                new MemberLevel { TenantId = tenant.Id, Name = "普通", Sort = 1, MinPoints = 0, Discount = 1.00m, GiftPoints = 0, Status = 1, CreateTime = DateTime.UtcNow },
                new MemberLevel { TenantId = tenant.Id, Name = "银卡", Sort = 2, MinPoints = 1000, Discount = 0.95m, GiftPoints = 50, Status = 1, CreateTime = DateTime.UtcNow },
                new MemberLevel { TenantId = tenant.Id, Name = "金卡", Sort = 3, MinPoints = 5000, Discount = 0.90m, GiftPoints = 200, Status = 1, CreateTime = DateTime.UtcNow },
                new MemberLevel { TenantId = tenant.Id, Name = "钻石", Sort = 4, MinPoints = 20000, Discount = 0.85m, GiftPoints = 500, Status = 1, CreateTime = DateTime.UtcNow }
            };

            _db.MemberLevels.AddRange(defaults);
            await _db.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Seed 14 feature toggle definitions into biz_feature_toggle table.
    /// </summary>
    private async Task EnsureFeatureTogglesAsync()
    {
        var seedFeatures = new List<FeatureToggle>
        {
            new() { Code = "feature:booking", Name = "预约功能", Sort = 0, Status = 1, Description = "在线预约、预约管理", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:scheduling", Name = "排班功能", Sort = 1, Status = 1, Description = "员工排班管理", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:staff", Name = "员工管理", Sort = 2, Status = 1, Description = "员工信息管理", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:client_miniapp", Name = "客户小程序", Sort = 3, Status = 1, Description = "客户自助预约小程序", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:customer", Name = "客户管理", Sort = 4, Status = 1, Description = "客户档案CRUD、预约记录查看", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:member", Name = "会员功能", Sort = 5, Status = 1, Description = "会员等级、积分管理", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:card", Name = "会员卡功能", Sort = 6, Status = 1, Description = "会员卡、次卡、储值卡", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:report_basic", Name = "基础报表", Sort = 7, Status = 1, Description = "基础数据报表", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:report_advanced", Name = "高级报表", Sort = 8, Status = 1, Description = "高级数据分析报表", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:marketing", Name = "营销功能", Sort = 9, Status = 1, Description = "营销活动、优惠券", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:multi-store", Name = "多门店功能", Sort = 10, Status = 1, Description = "多门店统一管理", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:api", Name = "API接口", Sort = 11, Status = 1, Description = "开放API接口", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:user_role", Name = "用户角色管理", Sort = 12, Status = 1, Description = "用户管理、角色权限分配", CreateTime = DateTime.UtcNow },
            new() { Code = "feature:online_payment", Name = "在线支付", Sort = 13, Status = 1, Description = "微信/支付宝在线支付", CreateTime = DateTime.UtcNow },
            new() { Code = "ai_chat_bot", Name = "AI智能客服", Description = "7×24自动接待客户咨询，引导预约", Icon = "robot", Sort = 100, CreateTime = DateTime.UtcNow },
            new() { Code = "ai_assistant", Name = "AI经营助手", Description = "自然语言查询经营数据，智能建议", Icon = "brain", Sort = 101, CreateTime = DateTime.UtcNow },
            new() { Code = "wechat_official_account", Name = "公众号对接", Description = "租户自有公众号消息推送、菜单导流", Icon = "wechat", Sort = 102, CreateTime = DateTime.UtcNow },
        };

        var existingCodes = await _db.FeatureToggles.Select(f => f.Code).ToListAsync();
        var toAdd = seedFeatures.Where(f => !existingCodes.Contains(f.Code)).ToList();
        if (toAdd.Count > 0)
        {
            _db.FeatureToggles.AddRange(toAdd);
            await _db.SaveChangesAsync();
        }
    }

    private static List<TenantPermission> BuildTenantPermissionCatalog()
    {
        var list = new List<TenantPermission>();
        long id = 1;

        void AddModule(string code, string name, string path, string icon, int sort, string[] actions, string? featureCode = null)
        {
            var parentId = id;
            list.Add(new TenantPermission
            {
                Id = id++, ParentId = 0, Code = code, Name = name,
                Type = 0, Module = code, FeatureCode = featureCode, Action = null,
                Path = path, Icon = icon, Sort = sort, Visible = 1, Status = 1,
                CreateTime = Now
            });
            var actionNames = new Dictionary<string, string>
            {
                { "view", "查看" }, { "create", "新增" }, { "edit", "编辑" }, { "delete", "删除" }
            };
            for (int i = 0; i < actions.Length; i++)
            {
                var act = actions[i];
                list.Add(new TenantPermission
                {
                    Id = id++, ParentId = parentId, Code = $"{code}:{act}",
                    Name = actionNames.GetValueOrDefault(act, act),
                    Type = 1, Module = code, FeatureCode = featureCode, Action = act,
                    Path = null, Icon = null, Sort = i, Visible = 0, Status = 1,
                    CreateTime = Now
                });
            }
        }

        // Module permissions — featureCode 关联功能模块
        AddModule("category", "分类管理", "/tenant/services/categories", "Menu", 1, new[] { "view", "create", "edit", "delete" }, "feature:booking");
        AddModule("service", "服务项目", "/tenant/services/items", "ShoppingCart", 2, new[] { "view", "create", "edit", "delete" }, "feature:booking");
        AddModule("staff", "员工管理", "/tenant/services/staff", "User", 3, new[] { "view", "create", "edit", "delete" }, "feature:staff");
        AddModule("schedule", "排班管理", "/tenant/services/schedule", "Calendar", 4, new[] { "view", "create", "edit", "delete" }, "feature:scheduling");
        AddModule("store", "门店管理", "/tenant/stores", "Shop", 5, new[] { "view", "create", "edit", "delete" }, "feature:booking");
        AddModule("reservation", "预约管理", "/tenant/reservations", "Calendar", 6, new[] { "view", "create", "edit", "delete" }, "feature:booking");
        AddModule("booking_rule", "预约设置", "/tenant/booking/rule", "Timer", 7, new[] { "view", "edit" }, "feature:booking");
        AddModule("customer", "客户管理", "/tenant/customers", "User", 8, new[] { "view", "create", "edit", "delete" });
        AddModule("member", "会员管理", "/tenant/members", "Avatar", 9, new[] { "view", "create", "edit", "delete" }, "feature:member");
        AddModule("card", "会员卡", "/tenant/cards", "CreditCard", 10, new[] { "view", "create", "edit", "delete" }, "feature:card");
        AddModule("marketing", "营销活动", "/tenant/marketing", "Promotion", 11, new[] { "view", "create", "edit", "delete" }, "feature:marketing");
        AddModule("banner", "轮播图管理", "/tenant/banners", "PictureFilled", 12, new[] { "view", "create", "edit", "delete" }, null);

        // report module (view only)
        var reportParentId = id;
        list.Add(new TenantPermission
        {
            Id = id++, ParentId = 0, Code = "report", Name = "报表",
            Type = 0, Module = "report", FeatureCode = "feature:report_basic", Action = null,
            Path = "/tenant/reports", Icon = "DataAnalysis", Sort = 13, Visible = 1, Status = 1,
            CreateTime = Now
        });
        list.Add(new TenantPermission
        {
            Id = id++, ParentId = reportParentId, Code = "report:view",
            Name = "查看报表",
            Type = 1, Module = "report", FeatureCode = "feature:report_basic", Action = "view",
            Path = null, Icon = null, Sort = 0, Visible = 0, Status = 1,
            CreateTime = Now
        });

        // System permissions for tenant (user/role/settings) — 不限制功能模块
        AddModule("user", "用户管理", "/tenant/users", "User", 14, new[] { "view", "create", "edit", "delete" }, "feature:user_role");
        AddModule("role", "角色管理", "/tenant/roles", "Avatar", 15, new[] { "view", "create", "edit", "delete" }, "feature:user_role");
        AddModule("settings", "设置", "/tenant/settings", "Tools", 16, new[] { "view", "edit" }, null);

        return list;
    }

    private static List<PackagePermission> BuildPackagePermissionBindings()
    {
        var bindings = new List<PackagePermission>();
        DateTime now = DateTime.UtcNow;
        long id = 1;

        void Add(long packageId, string code)
        {
            bindings.Add(new PackagePermission { Id = id++, PackageId = packageId, PermissionCode = code, CreateTime = now });
        }

        void AddMany(long packageId, string[] codes)
        {
            foreach (var c in codes) Add(packageId, c);
        }

        // Free (PackageId=1): category:view/create/edit, service:view/create/edit, store:view, reservation:view/create
        AddMany(1, new[] {
            "category:view", "category:create", "category:edit",
            "service:view", "service:create", "service:edit",
            "store:view",
            "reservation:view", "reservation:create",
            "booking_rule:view", "booking_rule:edit",
            "banner:view"
        });

        // Basic (PackageId=2): Free + category:delete, service:delete, staff:view/create/edit, store:edit
        AddMany(2, new[] {
            "category:view", "category:create", "category:edit", "category:delete",
            "service:view", "service:create", "service:edit", "service:delete",
            "staff:view", "staff:create", "staff:edit",
            "store:view", "store:edit",
            "reservation:view", "reservation:create",
            "booking_rule:view", "booking_rule:edit",
            "banner:view", "banner:create", "banner:edit", "banner:delete"
        });

        // Standard (PackageId=3): Basic + staff:delete, customer:view/create/edit, report:view, store:create
        AddMany(3, new[] {
            "category:view", "category:create", "category:edit", "category:delete",
            "service:view", "service:create", "service:edit", "service:delete",
            "staff:view", "staff:create", "staff:edit", "staff:delete",
            "store:view", "store:create", "store:edit",
            "reservation:view", "reservation:create",
            "booking_rule:view", "booking_rule:edit",
            "customer:view", "customer:create", "customer:edit",
            "report:view",
            "banner:view", "banner:create", "banner:edit", "banner:delete"
        });

        // Business (PackageId=4): Standard + customer:delete, member:view/create/edit/delete, store:delete
        AddMany(4, new[] {
            "category:view", "category:create", "category:edit", "category:delete",
            "service:view", "service:create", "service:edit", "service:delete",
            "staff:view", "staff:create", "staff:edit", "staff:delete",
            "store:view", "store:create", "store:edit", "store:delete",
            "reservation:view", "reservation:create",
            "booking_rule:view", "booking_rule:edit",
            "customer:view", "customer:create", "customer:edit", "customer:delete",
            "report:view",
            "member:view", "member:create", "member:edit", "member:delete",
            "banner:view", "banner:create", "banner:edit", "banner:delete"
        });

        // Flagship (PackageId=5): Business + card:view/create/edit/delete, marketing:view/create/edit/delete
        AddMany(5, new[] {
            "category:view", "category:create", "category:edit", "category:delete",
            "service:view", "service:create", "service:edit", "service:delete",
            "staff:view", "staff:create", "staff:edit", "staff:delete",
            "store:view", "store:create", "store:edit", "store:delete",
            "reservation:view", "reservation:create",
            "booking_rule:view", "booking_rule:edit",
            "customer:view", "customer:create", "customer:edit", "customer:delete",
            "report:view",
            "member:view", "member:create", "member:edit", "member:delete",
            "card:view", "card:create", "card:edit", "card:delete",
            "marketing:view", "marketing:create", "marketing:edit", "marketing:delete",
            "banner:view", "banner:create", "banner:edit", "banner:delete"
        });

        return bindings;
    }

    private static List<PackageFeature> BuildPackageFeatureBindings()
    {
        var bindings = new List<PackageFeature>();
        DateTime now = DateTime.UtcNow;
        long id = 1;

        void Add(long packageId, string featureCode)
        {
            bindings.Add(new PackageFeature { Id = id++, PackageId = packageId, FeatureCode = featureCode, CreateTime = now });
        }

        void AddMany(long packageId, string[] codes)
        {
            foreach (var c in codes) Add(packageId, c);
        }

        // Free (PackageId=1): only booking
        AddMany(1, new[] { "feature:booking" });

        // Basic (PackageId=2): booking + staff
        AddMany(2, new[] {
            "feature:booking", "feature:staff"
        });

        // Standard (PackageId=3): booking + staff + customer + report_basic
        AddMany(3, new[] {
            "feature:booking", "feature:staff", "feature:customer", "feature:report_basic"
        });

        // Business (PackageId=4): Standard + client_miniapp + member + multi-store + online_payment
        AddMany(4, new[] {
            "feature:booking", "feature:staff", "feature:customer", "feature:report_basic",
            "feature:client_miniapp", "feature:member", "feature:multi-store", "feature:online_payment"
        });

        // Flagship (PackageId=5): all features
        AddMany(5, new[] {
            "feature:booking", "feature:staff", "feature:customer", "feature:report_basic",
            "feature:client_miniapp", "feature:member", "feature:multi-store", "feature:online_payment",
            "feature:user_role", "feature:card", "feature:marketing", "feature:report_advanced", "feature:api"
        });

        return bindings;
    }
    private async Task EnsureSystemSeedDataAsync()
    {
        // Role: 超级管理员
        if (!await _db.Roles.AnyAsync())
        {
            _db.Roles.Add(new Role { Id = 1, Name = "超级管理员", Code = "super_admin", Description = "系统超级管理员", CreateTime = DateTime.UtcNow });
            await _db.SaveChangesAsync();
        }

        // User: admin/admin123
        if (!await _db.Users.AnyAsync())
        {
            var hash = BCrypt.Net.BCrypt.HashPassword("admin123");
            _db.Users.Add(new User { Id = 1, Username = "admin", Password = hash, Nickname = "超级管理员", Email = "admin@minbok.com", Status = 1, CreateTime = DateTime.UtcNow });
            await _db.SaveChangesAsync();
        }

        // UserRole: admin → super_admin
        if (!await _db.UserRoles.AnyAsync())
        {
            _db.UserRoles.Add(new UserRole { Id = 1, UserId = 1, RoleId = 1 });
            await _db.SaveChangesAsync();
        }

        // Config
        if (!await _db.Configs.AnyAsync())
        {
            var now = DateTime.UtcNow;
            _db.Configs.AddRange(
                new Config { Id = 1, ConfigKey = "site_title", ConfigValue = "MinBok", Description = "网站标题", CreateTime = now },
                new Config { Id = 2, ConfigKey = "site_keywords", ConfigValue = "MinBok", Description = "网站关键词", CreateTime = now },
                new Config { Id = 3, ConfigKey = "site_icp", ConfigValue = "", Description = "备案信息", CreateTime = now },
                new Config { Id = 4, ConfigKey = "site_copyright", ConfigValue = "Copyright © 2026 MinBok", Description = "版权信息", CreateTime = now }
            );
            await _db.SaveChangesAsync();
        }

        // Package: 5个套餐
        if (!await _db.Packages.AnyAsync())
        {
            var now = DateTime.UtcNow;
            _db.Packages.AddRange(
                new Package { Id = 1, Level = PackageLevel.Free, Name = "免费版", Price = 0, MaxStaff = 1, MaxStores = 1, MaxServices = 10, Features = "feature:booking", Description = "适合个人试用", CreateTime = now },
                new Package { Id = 2, Level = PackageLevel.Basic, Name = "基础版", Price = 99, MaxStaff = 3, MaxStores = 1, MaxServices = 20, Features = "feature:booking,feature:staff", Description = "适合小型店铺", CreateTime = now },
                new Package { Id = 3, Level = PackageLevel.Standard, Name = "标准版", Price = 199, MaxStaff = 10, MaxStores = 3, MaxServices = 50, Features = "feature:booking,feature:staff,feature:customer,feature:report_basic", Description = "适合中型店铺", CreateTime = now },
                new Package { Id = 4, Level = PackageLevel.Business, Name = "商务版", Price = 399, MaxStaff = 50, MaxStores = 10, MaxServices = 200, Features = "feature:booking,feature:staff,feature:customer,feature:report_basic,feature:client_miniapp,feature:member,feature:multi-store,feature:online_payment", Description = "适合大型连锁", CreateTime = now },
                new Package { Id = 5, Level = PackageLevel.Flagship, Name = "旗舰版", Price = 599, MaxStaff = -1, MaxStores = -1, MaxServices = -1, Features = "feature:booking,feature:staff,feature:customer,feature:report_basic,feature:client_miniapp,feature:member,feature:multi-store,feature:online_payment,feature:user_role,feature:card,feature:marketing,feature:report_advanced,feature:api", Description = "全功能开放", CreateTime = now }
            );
            await _db.SaveChangesAsync();
        }
    }
}
