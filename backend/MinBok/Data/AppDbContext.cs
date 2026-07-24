using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;
using MinBok.Common;
using MinBok.Models;

namespace MinBok.Data;

public class AppDbContext : DbContext
{
    private readonly SnowflakeIdGenerator _idGenerator;
    private readonly TenantContext _tenantContext;

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        SnowflakeIdGenerator idGenerator,
        TenantContext tenantContext) : base(options)
    {
        _idGenerator = idGenerator;
        _tenantContext = tenantContext;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<OperationLog> OperationLogs => Set<OperationLog>();
    public DbSet<ExceptionLog> ExceptionLogs => Set<ExceptionLog>();
    public DbSet<Config> Configs => Set<Config>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<TenantUser> TenantUsers => Set<TenantUser>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
    public DbSet<ServiceItem> ServiceItems => Set<ServiceItem>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<StoreServiceItem> StoreServiceItems => Set<StoreServiceItem>();
    public DbSet<TenantRole> TenantRoles => Set<TenantRole>();
    public DbSet<TenantRolePermission> TenantRolePermissions => Set<TenantRolePermission>();
    public DbSet<TenantPermission> TenantPermissions => Set<TenantPermission>();
    public DbSet<PackagePermission> PackagePermissions => Set<PackagePermission>();
    public DbSet<StaffSchedule> StaffSchedules => Set<StaffSchedule>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationItem> ReservationItems => Set<ReservationItem>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<MemberTransaction> MemberTransactions => Set<MemberTransaction>();
    public DbSet<MemberLevel> MemberLevels => Set<MemberLevel>();
    public DbSet<TenantPerm> TenantPerms => Set<TenantPerm>();
    public DbSet<TenantApprovalRecord> TenantApprovalRecords => Set<TenantApprovalRecord>();
    public DbSet<TenantNotification> TenantNotifications => Set<TenantNotification>();
    public DbSet<AdminMessage> AdminMessages => Set<AdminMessage>();
    public DbSet<ScheduleShift> ScheduleShifts => Set<ScheduleShift>();
    public DbSet<StaffShift> StaffShifts => Set<StaffShift>();
    public DbSet<SwapRequest> SwapRequests => Set<SwapRequest>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<MarketingActivity> MarketingActivities => Set<MarketingActivity>();
    public DbSet<UserCoupon> UserCoupons => Set<UserCoupon>();
    public DbSet<ActivityServiceItem> ActivityServiceItems => Set<ActivityServiceItem>();
    public DbSet<FeatureToggle> FeatureToggles => Set<FeatureToggle>();
    public DbSet<PackageFeature> PackageFeatures => Set<PackageFeature>();

    // Snowflake ID auto-assign for new ISnowflakeEntity entities
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<ISnowflakeEntity>())
        {
            if (entry.State == EntityState.Added && entry.Entity.Id == 0)
            {
                entry.Entity.Id = _idGenerator.NextId();
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }

    // Apply multi-tenant query filter for IMultiTenantEntity entities
    private void ApplyMultiTenantFilters(ModelBuilder modelBuilder)
    {
        var entityTypes = modelBuilder.Model.GetEntityTypes()
            .Where(t => typeof(IMultiTenantEntity).IsAssignableFrom(t.ClrType));

        foreach (var entityType in entityTypes)
        {
            var param = Expression.Parameter(entityType.ClrType, "e");
            var prop = Expression.Property(param, nameof(IMultiTenantEntity.TenantId));
            var tenantValue = Expression.Constant(_tenantContext?.TenantId ?? 0L);
            var condition = _tenantContext != null && _tenantContext.HasTenant
                ? (Expression)Expression.Equal(prop, Expression.Constant(_tenantContext.TenantId!.Value))
                : Expression.Constant(true); // No filter for platform-level
            var lambda = Expression.Lambda(condition, param);
            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Unique indexes
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<Role>().HasIndex(r => r.Code).IsUnique();
        modelBuilder.Entity<Permission>().HasIndex(p => p.Code).IsUnique();
        modelBuilder.Entity<Config>().HasIndex(c => c.ConfigKey).IsUnique();

        // Composite indexes
        modelBuilder.Entity<UserRole>().HasIndex(ur => new { ur.UserId, ur.RoleId }).IsUnique();
        modelBuilder.Entity<RolePermission>().HasIndex(rp => new { rp.RoleId, rp.PermissionId }).IsUnique();
        modelBuilder.Entity<TenantUser>().HasIndex(tu => new { tu.TenantId, tu.Username }).IsUnique();
        modelBuilder.Entity<Store>().HasIndex(s => new { s.TenantId, s.StoreName }).IsUnique();
        modelBuilder.Entity<ServiceCategory>().HasIndex(s => new { s.TenantId, s.Name }).IsUnique();
        modelBuilder.Entity<ServiceItem>().HasIndex(s => new { s.TenantId, s.Name }).IsUnique();
        modelBuilder.Entity<Staff>().HasIndex(s => new { s.TenantId, s.Name }).IsUnique();
        modelBuilder.Entity<StoreServiceItem>().HasIndex(s => new { s.StoreId, s.ServiceItemId }).IsUnique();
        modelBuilder.Entity<TenantRole>().HasIndex(r => new { r.TenantId, r.Name }).IsUnique();
        modelBuilder.Entity<TenantRolePermission>().HasIndex(rp => new { rp.RoleId, rp.PermissionCode }).IsUnique();
        modelBuilder.Entity<TenantPermission>().HasIndex(p => p.Code).IsUnique();
        modelBuilder.Entity<TenantPermission>().HasIndex(p => p.ParentId);
        modelBuilder.Entity<PackagePermission>().HasIndex(pp => new { pp.PackageId, pp.PermissionCode }).IsUnique();
        modelBuilder.Entity<StaffSchedule>().HasIndex(s => new { s.TenantId, s.StaffId, s.DateType, s.DayOfWeek });
        modelBuilder.Entity<Customer>().HasIndex(c => new { c.TenantId, c.Phone });
        modelBuilder.Entity<Reservation>().HasIndex(r => new { r.TenantId, r.AppointmentDate });
        modelBuilder.Entity<Reservation>().HasIndex(r => new { r.TenantId, r.Status });
        modelBuilder.Entity<ReservationItem>().HasIndex(i => new { i.TenantId, i.StaffId, i.StartTime });

        // Member/Card/Transaction/Level indexes
        modelBuilder.Entity<Member>().HasIndex(m => new { m.TenantId, m.Phone });
        modelBuilder.Entity<Member>().HasIndex(m => new { m.TenantId, m.Level });
        modelBuilder.Entity<Member>().HasIndex(m => new { m.TenantId, m.CustomerId });
        modelBuilder.Entity<Card>().HasIndex(c => new { c.TenantId, c.MemberId });
        modelBuilder.Entity<Card>().HasIndex(c => new { c.TenantId, c.CardNo }).IsUnique();
        modelBuilder.Entity<Card>().HasIndex(c => new { c.TenantId, c.Status });
        modelBuilder.Entity<MemberTransaction>().HasIndex(t => new { t.TenantId, t.MemberId, t.CreateTime });
        modelBuilder.Entity<MemberTransaction>().HasIndex(t => new { t.TenantId, t.CardId, t.CreateTime });
        modelBuilder.Entity<MemberTransaction>().HasIndex(t => new { t.TenantId, t.ReservationId });
        modelBuilder.Entity<MemberLevel>().HasIndex(l => new { l.TenantId, l.Sort });
        modelBuilder.Entity<MemberLevel>().HasIndex(l => new { l.TenantId, l.Status });

        // TenantPerm
        modelBuilder.Entity<TenantPerm>().HasIndex(tp => new { tp.TenantId, tp.PermissionCode }).IsUnique();

        // TenantApprovalRecord
        modelBuilder.Entity<TenantApprovalRecord>().HasIndex(r => r.TenantId);
        modelBuilder.Entity<TenantApprovalRecord>().HasIndex(r => r.CreatedAt);

        // TenantNotification
        modelBuilder.Entity<TenantNotification>().HasIndex(n => n.TenantId);
        modelBuilder.Entity<TenantNotification>().HasIndex(n => n.Status);

        // AdminMessage
        modelBuilder.Entity<AdminMessage>().HasIndex(m => new { m.AdminId, m.IsRead });
        modelBuilder.Entity<AdminMessage>().HasIndex(m => m.CreatedAt);

        // Schedule Shift
        modelBuilder.Entity<ScheduleShift>().HasIndex(s => new { s.TenantId, s.ShiftType });
        modelBuilder.Entity<ScheduleShift>().HasIndex(s => new { s.TenantId, s.Name }).IsUnique();

        // Staff Shift
        modelBuilder.Entity<StaffShift>().HasIndex(s => new { s.TenantId, s.StaffId, s.WorkDate }).IsUnique();
        modelBuilder.Entity<StaffShift>().HasIndex(s => new { s.TenantId, s.WorkDate });

        // Swap Request
        modelBuilder.Entity<SwapRequest>().HasIndex(s => new { s.TenantId, s.Status });

        // Coupon
        modelBuilder.Entity<Coupon>().HasIndex(c => new { c.TenantId, c.CouponType });
        modelBuilder.Entity<Coupon>().HasIndex(c => new { c.TenantId, c.Status });

        // Marketing Activity
        modelBuilder.Entity<MarketingActivity>().HasIndex(a => new { a.TenantId, a.Status });
        modelBuilder.Entity<MarketingActivity>().HasIndex(a => new { a.TenantId, a.ActivityType });

        // UserCoupon
        modelBuilder.Entity<UserCoupon>().HasIndex(u => new { u.TenantId, u.CouponId });
        modelBuilder.Entity<UserCoupon>().HasIndex(u => new { u.TenantId, u.CustomerId, u.Status });
        modelBuilder.Entity<UserCoupon>().HasIndex(u => new { u.TenantId, u.Status });

        // ActivityServiceItem
        modelBuilder.Entity<ActivityServiceItem>().HasIndex(a => new { a.TenantId, a.ActivityId });
        modelBuilder.Entity<ActivityServiceItem>().HasIndex(a => new { a.ActivityId, a.ServiceItemId }).IsUnique();

        // FeatureToggle
        modelBuilder.Entity<FeatureToggle>().HasIndex(f => f.Code).IsUnique();

        // PackageFeature
        modelBuilder.Entity<PackageFeature>().HasIndex(pf => new { pf.PackageId, pf.FeatureCode }).IsUnique();

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Permissions
            // Permission seed for IDs 54-59 handled by DataSeeder
            modelBuilder.Entity<Permission>().HasData(
            // System management
            new Permission { Id = 1, ParentId = 0, Name = "系统管理", Code = "system", Type = 0, Path = "/system", Component = "Layout", Icon = "Setting", Sort = 1, Visible = 1, CreateTime = now },
            new Permission { Id = 2, ParentId = 1, Name = "用户管理", Code = "system:user", Type = 0, Path = "/system/users", Component = "system/user/index", Icon = "User", Sort = 1, Visible = 1, CreateTime = now },
            new Permission { Id = 3, ParentId = 1, Name = "角色管理", Code = "system:role", Type = 0, Path = "/system/roles", Component = "system/role/index", Icon = "Avatar", Sort = 2, Visible = 1, CreateTime = now },
            new Permission { Id = 4, ParentId = 1, Name = "权限管理", Code = "system:permission", Type = 0, Path = "/system/permissions", Component = "system/permission/index", Icon = "Lock", Sort = 3, Visible = 1, CreateTime = now },
            // Log management
            new Permission { Id = 5, ParentId = 0, Name = "日志管理", Code = "logs", Type = 0, Path = "/logs", Component = "Layout", Icon = "Document", Sort = 2, Visible = 1, CreateTime = now },
            new Permission { Id = 6, ParentId = 5, Name = "操作日志", Code = "logs:operation", Type = 0, Path = "/logs/operation", Component = "logs/operation/index", Icon = "Edit", Sort = 1, Visible = 1, CreateTime = now },
            new Permission { Id = 7, ParentId = 5, Name = "异常日志", Code = "logs:exception", Type = 0, Path = "/logs/exception", Component = "logs/exception/index", Icon = "Warning", Sort = 2, Visible = 1, CreateTime = now },
            // Dashboard
            new Permission { Id = 8, ParentId = 0, Name = "首页", Code = "dashboard", Type = 0, Path = "/dashboard", Component = "dashboard/index", Icon = "HomeFilled", Sort = 0, Visible = 1, CreateTime = now },
            // Button permissions
            new Permission { Id = 9,  ParentId = 2, Name = "查询用户", Code = "system:user:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 10, ParentId = 2, Name = "新增用户", Code = "system:user:add", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            new Permission { Id = 11, ParentId = 2, Name = "编辑用户", Code = "system:user:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = now },
            new Permission { Id = 12, ParentId = 2, Name = "删除用户", Code = "system:user:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = now },
            new Permission { Id = 13, ParentId = 3, Name = "查询角色", Code = "system:role:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 14, ParentId = 3, Name = "新增角色", Code = "system:role:add", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            new Permission { Id = 15, ParentId = 3, Name = "编辑角色", Code = "system:role:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = now },
            new Permission { Id = 16, ParentId = 3, Name = "删除角色", Code = "system:role:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = now },
            new Permission { Id = 17, ParentId = 4, Name = "查询权限", Code = "system:permission:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 18, ParentId = 4, Name = "新增权限", Code = "system:permission:add", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            new Permission { Id = 19, ParentId = 4, Name = "编辑权限", Code = "system:permission:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = now },
            new Permission { Id = 20, ParentId = 4, Name = "删除权限", Code = "system:permission:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = now },
            // Log button permissions
            new Permission { Id = 21, ParentId = 6, Name = "查询操作日志", Code = "logs:operation:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 22, ParentId = 6, Name = "删除操作日志", Code = "logs:operation:delete", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            new Permission { Id = 23, ParentId = 7, Name = "查询异常日志", Code = "logs:exception:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 24, ParentId = 7, Name = "删除异常日志", Code = "logs:exception:delete", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            // System settings
            new Permission { Id = 25, ParentId = 1, Name = "系统设置", Code = "system:config", Type = 0, Path = "/system/settings", Component = "system/settings/index", Icon = "Tools", Sort = 4, Visible = 1, CreateTime = now },
            new Permission { Id = 26, ParentId = 25, Name = "查询系统设置", Code = "system:config:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 27, ParentId = 25, Name = "编辑系统设置", Code = "system:config:edit", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            // Tenant management
            new Permission { Id = 28, ParentId = 46, Name = "租户管理", Code = "system:tenant", Type = 0, Path = "/system/tenants", Component = "system/tenant/index", Icon = "Avatar", Sort = 5, Visible = 1, CreateTime = now },
            new Permission { Id = 29, ParentId = 28, Name = "查询租户", Code = "system:tenant:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 30, ParentId = 28, Name = "新增租户", Code = "system:tenant:add", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            new Permission { Id = 31, ParentId = 28, Name = "编辑租户", Code = "system:tenant:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = now },
            new Permission { Id = 32, ParentId = 28, Name = "删除租户", Code = "system:tenant:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = now },
            // Package management
            new Permission { Id = 33, ParentId = 46, Name = "套餐管理", Code = "system:package", Type = 0, Path = "/system/packages", Component = "system/package/index", Icon = "ShoppingCart", Sort = 6, Visible = 1, CreateTime = now },
            new Permission { Id = 34, ParentId = 33, Name = "查询套餐", Code = "system:package:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 35, ParentId = 33, Name = "编辑套餐", Code = "system:package:edit", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            // Tenant user management
            new Permission { Id = 36, ParentId = 46, Name = "租户用户管理", Code = "system:tenant-user", Type = 0, Path = "/system/tenant-users", Component = "system/tenant-user/index", Icon = "User", Sort = 8, Visible = 1, CreateTime = now },
            new Permission { Id = 37, ParentId = 36, Name = "查询租户用户", Code = "system:tenant-user:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 38, ParentId = 36, Name = "新增租户用户", Code = "system:tenant-user:add", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            new Permission { Id = 39, ParentId = 36, Name = "编辑租户用户", Code = "system:tenant-user:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = now },
            new Permission { Id = 40, ParentId = 36, Name = "删除租户用户", Code = "system:tenant-user:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = now },
            // Store management
            new Permission { Id = 41, ParentId = 46, Name = "门店管理", Code = "system:store", Type = 0, Path = "/system/stores", Component = "system/store/index", Icon = "Shop", Sort = 9, Visible = 1, CreateTime = now },
            new Permission { Id = 42, ParentId = 41, Name = "查询门店", Code = "system:store:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 43, ParentId = 41, Name = "新增门店", Code = "system:store:add", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            new Permission { Id = 44, ParentId = 41, Name = "编辑门店", Code = "system:store:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = now },
            new Permission { Id = 45, ParentId = 41, Name = "删除门店", Code = "system:store:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = now },
            // Tenant system
            new Permission { Id = 46, ParentId = 0, Name = "租户系统", Code = "tenant", Type = 0, Path = "/tenant", Component = "Layout", Icon = "Avatar", Sort = 7, Visible = 1, CreateTime = now },
            // Tenant permission catalog management
            new Permission { Id = 47, ParentId = 1, Name = "租户权限目录", Code = "system:tenant-permission", Type = 0, Path = "/system/tenant-permissions", Component = "system/tenant-permission/index", Icon = "Lock", Sort = 10, Visible = 1, CreateTime = now },
            new Permission { Id = 48, ParentId = 47, Name = "查询租户权限", Code = "system:tenant-permission:query", Type = 1, Sort = 0, Visible = 0, CreateTime = now },
            new Permission { Id = 49, ParentId = 47, Name = "新增租户权限", Code = "system:tenant-permission:add", Type = 1, Sort = 1, Visible = 0, CreateTime = now },
            new Permission { Id = 50, ParentId = 47, Name = "编辑租户权限", Code = "system:tenant-permission:edit", Type = 1, Sort = 2, Visible = 0, CreateTime = now },
            new Permission { Id = 51, ParentId = 47, Name = "删除租户权限", Code = "system:tenant-permission:delete", Type = 1, Sort = 3, Visible = 0, CreateTime = now },
            new Permission { Id = 52, ParentId = 47, Name = "同步租户权限", Code = "system:tenant-permission:sync", Type = 1, Sort = 4, Visible = 0, CreateTime = now },
            new Permission { Id = 53, ParentId = 33, Name = "查询套餐权限", Code = "system:package:permission", Type = 1, Sort = 2, Visible = 0, CreateTime = now }
            // IDs 54-59 handled by DataSeeder (tenant-approval, notification config)
        );

        // Roles
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "超级管理员", Code = "super_admin", Description = "系统超级管理员，拥有所有权限", CreateTime = now }
        );

        // Users
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", Password = passwordHash, Nickname = "超级管理员", Email = "admin@minbok.com", Status = 1, CreateTime = now }
        );

        // User-Role assignment
        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { Id = 1, UserId = 1, RoleId = 1 }
        );

        // Role-Permission assignment (super_admin gets all permissions 1-59)
        for (long i = 1; i <= 59; i++)
        {
            modelBuilder.Entity<RolePermission>().HasData(
                new RolePermission { Id = i, RoleId = 1, PermissionId = i }
            );
        }

        // Config seed data
        modelBuilder.Entity<Config>().HasData(
            new Config { Id = 1, ConfigKey = "site_title", ConfigValue = "MinBok", Description = "网站标题", CreateTime = now },
            new Config { Id = 2, ConfigKey = "site_keywords", ConfigValue = "MinBok,RBAC后台管理", Description = "网站关键词", CreateTime = now },
            new Config { Id = 3, ConfigKey = "site_icp", ConfigValue = "", Description = "备案信息", CreateTime = now },
            new Config { Id = 4, ConfigKey = "site_copyright", ConfigValue = "Copyright © 2026 MinBok. All rights reserved.", Description = "版权信息", CreateTime = now },
            new Config { Id = 5, ConfigKey = "dingtalk_webhook_url", ConfigValue = "", Description = "钉钉Webhook地址", CreateTime = now },
            new Config { Id = 6, ConfigKey = "dingtalk_webhook_enabled", ConfigValue = "false", Description = "是否启用钉钉通知", CreateTime = now },
            new Config { Id = 7, ConfigKey = "dingtalk_webhook_secret", ConfigValue = "", Description = "钉钉签名密钥", CreateTime = now },
            new Config { Id = 8, ConfigKey = "approval_notify_admin", ConfigValue = "true", Description = "新注册是否通知超管", CreateTime = now },
            new Config { Id = 9, ConfigKey = "notification_retry_times", ConfigValue = "1", Description = "通知最大重试次数", CreateTime = now },
            new Config { Id = 10, ConfigKey = "notification_retry_interval", ConfigValue = "30", Description = "重试间隔（秒）", CreateTime = now }
        );

        // Package seed data
        modelBuilder.Entity<Package>().HasData(
            new Package { Id = 1, Level = PackageLevel.Free, Name = "免费版", Price = 0, MaxStaff = 1, MaxStores = 1, MaxServices = 10, MaxAdminUsers = 0, MaxDailyReservations = 10, DataRetentionDays = 7, Features = "feature:booking", Description = "适合个人试用", CreateTime = now },
            new Package { Id = 2, Level = PackageLevel.Basic, Name = "基础版", Price = 99, MaxStaff = 3, MaxStores = 1, MaxServices = 20, MaxAdminUsers = 1, MaxDailyReservations = 100, DataRetentionDays = 90, Features = "feature:booking,feature:staff", Description = "适合小型店铺", CreateTime = now },
            new Package { Id = 3, Level = PackageLevel.Standard, Name = "标准版", Price = 199, MaxStaff = 10, MaxStores = 3, MaxServices = 50, MaxAdminUsers = 3, MaxDailyReservations = 500, DataRetentionDays = 365, Features = "feature:booking,feature:staff,feature:customer,feature:report_basic", Description = "适合中型店铺", CreateTime = now },
            new Package { Id = 4, Level = PackageLevel.Business, Name = "商务版", Price = 399, MaxStaff = 50, MaxStores = 10, MaxServices = 200, MaxAdminUsers = 10, MaxDailyReservations = 2000, DataRetentionDays = 730, Features = "feature:booking,feature:staff,feature:customer,feature:report_basic,feature:client_miniapp,feature:member,feature:multi-store,feature:online_payment", Description = "适合大型连锁", CreateTime = now },
            new Package { Id = 5, Level = PackageLevel.Flagship, Name = "旗舰版", Price = 599, MaxStaff = -1, MaxStores = -1, MaxServices = -1, MaxAdminUsers = -1, MaxDailyReservations = -1, DataRetentionDays = -1, Features = "feature:booking,feature:staff,feature:customer,feature:report_basic,feature:client_miniapp,feature:member,feature:multi-store,feature:online_payment,feature:user_role,feature:card,feature:marketing,feature:report_advanced,feature:api", Description = "全功能开放", CreateTime = now }
        );

        // PackagePermission seed data - use SQL script to initialize
        // See: backend/MinBok/Scripts/init_package_permissions.sql
    }
}
