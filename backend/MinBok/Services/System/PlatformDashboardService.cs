using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Common;

namespace MinBok.Services.System;

public class PlatformDashboardService
{
    private readonly AppDbContext _db;

    public PlatformDashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetDashboard()
    {
        var now = ChinaTime.Now;
        var today = now.Date;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var lastMonthStart = monthStart.AddMonths(-1);

        // Tenants
        var totalTenants = await _db.Tenants.CountAsync();
        var activeTenants = await _db.Tenants.CountAsync(t => t.Status == 1);
        var pendingApproval = await _db.Tenants.CountAsync(t => t.Status == 0);
        var newTenantsThisMonth = await _db.Tenants.CountAsync(t => t.CreateTime >= monthStart);

        // System users
        var totalUsers = await _db.Users.CountAsync(u => u.Status == 1);

        // Tenant growth trend (last 12 months)
        var trendStart = monthStart.AddMonths(-11);
        var tenants = await _db.Tenants
            .Where(t => t.CreateTime >= trendStart)
            .ToListAsync();

        var growthTrend = Enumerable.Range(0, 12)
            .Select(i =>
            {
                var m = monthStart.AddMonths(-11 + i);
                var count = tenants.Count(t => t.CreateTime.Year == m.Year && t.CreateTime.Month == m.Month);
                return new
                {
                    month = m.ToString("MM月"),
                    value = count
                };
            }).ToList();

        // Total revenue from all completed reservations (platform-wide)
        var totalRevenue = await _db.Reservations
            .Where(r => r.Status == 3)
            .SumAsync(r => (decimal?)r.TotalPrice) ?? 0;

        var monthRevenue = await _db.Reservations
            .Where(r => r.Status == 3 && r.AppointmentDate >= monthStart)
            .SumAsync(r => (decimal?)r.TotalPrice) ?? 0;

        var prevMonthRevenue = await _db.Reservations
            .Where(r => r.Status == 3 && r.AppointmentDate >= lastMonthStart && r.AppointmentDate < monthStart)
            .SumAsync(r => (decimal?)r.TotalPrice) ?? 0;

        var revenueChange = prevMonthRevenue > 0
            ? Math.Round((double)(monthRevenue - prevMonthRevenue) / (double)prevMonthRevenue * 100, 1)
            : (monthRevenue > 0 ? 100 : 0);

        // Recent tenants
        var recentTenants = await _db.Tenants
            .OrderByDescending(t => t.Id)
            .Take(5)
            .Select(t => new
            {
                t.Id,
                t.TenantName,
                t.TenantCode,
                t.ContactName,
                t.ContactPhone,
                t.Status,
                t.CreateTime
            })
            .ToListAsync();

        return ApiResponse.Success(new
        {
            tenants = new
            {
                total = totalTenants,
                active = activeTenants,
                pendingApproval,
                newThisMonth = newTenantsThisMonth,
                label = "租户总数"
            },
            users = new
            {
                total = totalUsers,
                label = "系统用户"
            },
            revenue = new
            {
                total = totalRevenue,
                monthRevenue,
                monthChange = revenueChange,
                label = "平台营收"
            },
            growthTrend = new
            {
                labels = growthTrend.Select(g => g.month),
                data = growthTrend.Select(g => g.value)
            },
            recentTenants
        });
    }
}