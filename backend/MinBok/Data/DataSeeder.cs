using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services;

public class DataSeeder
{
    private readonly AppDbContext _db;

    private const long TenantSystemId = 46;

    private static readonly Permission[] SeedPermissions =
    {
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
        new() { Id = 56, ParentId = 54, Name = "审批处理", Code = "system:tenant-approval:approve", Type = 1, Sort = 1, Visible = 0, CreateTime = Now }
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
        await EnsureTenantPermissionCatalogAsync();
        await EnsureDefaultTenantRolesAsync();
        await EnsureDefaultMemberLevelsAsync();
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
        var maxExistingId = await _db.RolePermissions
            .Where(rp => rp.RoleId == 1)
            .MaxAsync(rp => (long?)rp.PermissionId) ?? 0;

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

    /// <summary>
    /// Seed tenant permission catalog (47 entries) and package-permission bindings
    /// </summary>
    private async Task EnsureTenantPermissionCatalogAsync()
    {
        await EnsureTenantPermissionsAsync();
        await EnsurePackagePermissionsAsync();
    }

    private async Task EnsureTenantPermissionsAsync()
    {
        var seedCatalog = BuildTenantPermissionCatalog();
        var existingCodes = await _db.TenantPermissions.Select(p => p.Code).ToListAsync();

        var toAdd = seedCatalog.Where(p => !existingCodes.Contains(p.Code)).ToList();
        if (toAdd.Count > 0)
        {
            _db.TenantPermissions.AddRange(toAdd);
            await _db.SaveChangesAsync();
        }
    }

    private async Task EnsurePackagePermissionsAsync()
    {
        var seedBindings = BuildPackagePermissionBindings();
        var existing = await _db.PackagePermissions.ToListAsync();

        var toAdd = seedBindings
            .Where(b => !existing.Any(e => e.PackageId == b.PackageId && e.PermissionCode == b.PermissionCode))
            .ToList();

        if (toAdd.Count > 0)
        {
            _db.PackagePermissions.AddRange(toAdd);
            await _db.SaveChangesAsync();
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

    private static List<TenantPermission> BuildTenantPermissionCatalog()
    {
        var list = new List<TenantPermission>();
        long id = 1;

        void AddModule(string code, string name, string path, string icon, int sort, string[] actions)
        {
            var parentId = id;
            list.Add(new TenantPermission
            {
                Id = id++, ParentId = 0, Code = code, Name = name,
                Type = 0, Module = code, Action = null,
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
                    Type = 1, Module = code, Action = act,
                    Path = null, Icon = null, Sort = i, Visible = 0, Status = 1,
                    CreateTime = Now
                });
            }
        }

        // Feature toggles root
        var featureRootId = id;
        list.Add(new TenantPermission
        {
            Id = id++, ParentId = 0, Code = "feature", Name = "功能开关",
            Type = 0, Module = "feature", Action = null,
            Path = null, Icon = "Switch", Sort = 0, Visible = 1, Status = 1,
            CreateTime = Now
        });
        var features = new[]
        {
            ("feature:booking", "预约功能", 0),
            ("feature:scheduling", "排班功能", 1),
            ("feature:staff", "员工管理", 2),
            ("feature:client_miniapp", "客户小程序", 3),
            ("feature:store", "门店管理", 4),
            ("feature:member", "会员功能", 5),
            ("feature:card", "会员卡功能", 6),
            ("feature:report_basic", "基础报表", 7),
            ("feature:report_advanced", "高级报表", 8),
            ("feature:marketing", "营销功能", 9),
            ("feature:api", "API接口", 10),
            ("feature:multi-store", "多门店功能", 11),
        };
        foreach (var (code, name, sort) in features)
        {
            var parts = code.Split(':');
            list.Add(new TenantPermission
            {
                Id = id++, ParentId = featureRootId, Code = code, Name = name,
                Type = 2, Module = parts[0], Action = parts[1],
                Path = null, Icon = null, Sort = sort, Visible = 1, Status = 1,
                CreateTime = Now
            });
        }

        // Module permissions
        AddModule("category", "分类管理", "/tenant/services/categories", "Menu", 1, new[] { "view", "create", "edit", "delete" });
        AddModule("service", "服务项目", "/tenant/services/items", "ShoppingCart", 2, new[] { "view", "create", "edit", "delete" });
        AddModule("staff", "员工管理", "/tenant/services/staff", "User", 3, new[] { "view", "create", "edit", "delete" });
        AddModule("schedule", "排班管理", "/tenant/services/schedule", "Calendar", 4, new[] { "view", "create", "edit", "delete" });
        AddModule("store", "门店管理", "/tenant/stores", "Shop", 5, new[] { "view", "create", "edit", "delete" });
        AddModule("reservation", "预约管理", "/tenant/reservations", "Calendar", 6, new[] { "view", "create", "edit", "delete" });
        AddModule("customer", "客户管理", "/tenant/customers", "User", 7, new[] { "view", "create", "edit", "delete" });
        AddModule("member", "会员管理", "/tenant/members", "Avatar", 8, new[] { "view", "create", "edit", "delete" });
        AddModule("card", "会员卡", "/tenant/cards", "CreditCard", 9, new[] { "view", "create", "edit", "delete" });
        AddModule("marketing", "营销活动", "/tenant/marketing", "Promotion", 10, new[] { "view", "create", "edit", "delete" });

        // report module (view only)
        var reportParentId = id;
        list.Add(new TenantPermission
        {
            Id = id++, ParentId = 0, Code = "report", Name = "报表",
            Type = 0, Module = "report", Action = null,
            Path = "/tenant/reports", Icon = "DataAnalysis", Sort = 11, Visible = 1, Status = 1,
            CreateTime = Now
        });
        list.Add(new TenantPermission
        {
            Id = id++, ParentId = reportParentId, Code = "report:view",
            Name = "查看报表",
            Type = 1, Module = "report", Action = "view",
            Path = null, Icon = null, Sort = 0, Visible = 0, Status = 1,
            CreateTime = Now
        });

        // System permissions for tenant (user/role/settings)
        AddModule("user", "用户管理", "/tenant/users", "User", 12, new[] { "view", "create", "edit", "delete" });
        AddModule("role", "角色管理", "/tenant/roles", "Avatar", 13, new[] { "view", "create", "edit", "delete" });
        AddModule("settings", "设置", "/tenant/settings", "Tools", 14, new[] { "view", "edit" });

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

        // Free (PackageId=1): basic view + create/edit on category/service
        AddMany(1, new[] {
            "feature:booking",
            "category:view", "category:create", "category:edit",
            "service:view", "service:create", "service:edit",
            "staff:view",
            "store:view",
            "reservation:view", "reservation:create",
            "customer:view"
        });

        // Basic (PackageId=2): + delete, staff CRUD, schedule CRUD
        AddMany(2, new[] {
            "feature:booking", "feature:scheduling", "feature:staff", "feature:client_miniapp",
            "category:view", "category:create", "category:edit", "category:delete",
            "service:view", "service:create", "service:edit", "service:delete",
            "staff:view", "staff:create", "staff:edit",
            "schedule:view", "schedule:create", "schedule:edit", "schedule:delete",
            "store:view",
            "reservation:view", "reservation:create",
            "customer:view"
        });

        // Standard (PackageId=3): + staff delete, reservation/customer CRUD, report
        AddMany(3, new[] {
            "feature:booking", "feature:scheduling", "feature:staff", "feature:client_miniapp",
            "feature:store", "feature:member", "feature:report_basic",
            "category:view", "category:create", "category:edit", "category:delete",
            "service:view", "service:create", "service:edit", "service:delete",
            "staff:view", "staff:create", "staff:edit", "staff:delete",
            "schedule:view", "schedule:create", "schedule:edit", "schedule:delete",
            "store:view", "store:create", "store:edit",
            "reservation:view", "reservation:create", "reservation:edit", "reservation:delete",
            "customer:view", "customer:create", "customer:edit",
            "report:view"
        });

        // Business (PackageId=4): + member/card, multi-store
        AddMany(4, new[] {
            "feature:booking", "feature:scheduling", "feature:staff", "feature:client_miniapp",
            "feature:store", "feature:member", "feature:report_basic", "feature:marketing",
            "category:view", "category:create", "category:edit", "category:delete",
            "service:view", "service:create", "service:edit", "service:delete",
            "staff:view", "staff:create", "staff:edit", "staff:delete",
            "schedule:view", "schedule:create", "schedule:edit", "schedule:delete",
            "store:view", "store:create", "store:edit", "store:delete",
            "reservation:view", "reservation:create", "reservation:edit", "reservation:delete",
            "customer:view", "customer:create", "customer:edit", "customer:delete",
            "member:view", "member:create", "member:edit", "member:delete",
            "card:view", "card:create", "card:edit", "card:delete",
            "report:view"
        });

        // Enterprise (PackageId=5): + marketing, multi-store feature
        AddMany(5, new[] {
            "feature:booking", "feature:scheduling", "feature:staff", "feature:client_miniapp",
            "feature:store", "feature:member", "feature:report_basic", "feature:marketing",
            "feature:report_advanced", "feature:api",
            "category:view", "category:create", "category:edit", "category:delete",
            "service:view", "service:create", "service:edit", "service:delete",
            "staff:view", "staff:create", "staff:edit", "staff:delete",
            "schedule:view", "schedule:create", "schedule:edit", "schedule:delete",
            "store:view", "store:create", "store:edit", "store:delete",
            "reservation:view", "reservation:create", "reservation:edit", "reservation:delete",
            "customer:view", "customer:create", "customer:edit", "customer:delete",
            "member:view", "member:create", "member:edit", "member:delete",
            "card:view", "card:create", "card:edit", "card:delete",
            "marketing:view", "marketing:create", "marketing:edit", "marketing:delete",
            "report:view"
        });

        return bindings;
    }
}
