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
    public DbSet<AiKnowledge> AiKnowledges => Set<AiKnowledge>();
    public DbSet<AiChatLog> AiChatLogs => Set<AiChatLog>();
    public DbSet<AiAssistantLog> AiAssistantLogs => Set<AiAssistantLog>();
    public DbSet<AiUsage> AiUsages => Set<AiUsage>();
    public DbSet<BookingRule> BookingRules => Set<BookingRule>();
    public DbSet<Banner> Banners => Set<Banner>();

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

        modelBuilder.Entity<Tenant>().HasIndex(t => t.TenantCode).IsUnique();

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

        // BookingRule：每个门店每天唯一
        modelBuilder.Entity<BookingRule>().HasIndex(b => new { b.TenantId, b.StoreId, b.Weekday }).IsUnique();

        // Banner
        modelBuilder.Entity<Banner>().HasIndex(b => new { b.TenantId, b.Sort });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // 所有种子数据由 DataSeeder 处理，不在 Migration 中插入
    }
}
