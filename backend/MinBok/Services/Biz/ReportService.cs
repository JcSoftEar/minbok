using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;

namespace MinBok.Services.Biz;

public class ReportService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ReportService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    private DateTime GetStartDate(string timeRange, DateTime? dateFrom, DateTime? dateTo)
    {
        var now = ChinaTime.Now.Date;
        return timeRange switch
        {
            "today" => now,
            "7days" => now.AddDays(-6),
            "30days" => now.AddDays(-29),
            "custom" when dateFrom.HasValue => dateFrom.Value,
            _ => now.AddDays(-29)
        };
    }

    private DateTime GetEndDate(string timeRange, DateTime? dateFrom, DateTime? dateTo)
    {
        var now = ChinaTime.Now.Date;
        return timeRange switch
        {
            "today" => now,
            "7days" => now,
            "30days" => now,
            "custom" when dateTo.HasValue => dateTo.Value,
            _ => now
        };
    }

    public async Task<ApiResponse> GetDashboard(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var prevStart = startDate.AddDays(-(endDate - startDate).Days - 1);
        var prevEnd = startDate.AddDays(-1);

        // Current period
        var reservations = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= startDate && r.AppointmentDate <= endDate && r.Status != 4)
            .ToListAsync();

        var currentRevenue = reservations.Where(r => r.Status == 3).Sum(r => r.TotalPrice);
        var currentAppointments = reservations.Count;
        var newCustomers = await _db.Customers
            .CountAsync(c => c.TenantId == tenantId && c.CreateTime >= startDate && c.CreateTime <= endDate.AddDays(1));

        // Previous period
        var prevReservations = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= prevStart && r.AppointmentDate <= prevEnd && r.Status != 4)
            .ToListAsync();
        var prevRevenue = prevReservations.Where(r => r.Status == 3).Sum(r => r.TotalPrice);
        var prevAppointments = prevReservations.Count;

        // Repurchase rate
        var totalCustomers = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= startDate && r.AppointmentDate <= endDate)
            .Select(r => r.CustomerId)
            .Distinct()
            .CountAsync();
        var repeatCustomers = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= startDate && r.AppointmentDate <= endDate && r.CustomerId != null)
            .GroupBy(r => r.CustomerId)
            .Where(g => g.Count() > 1)
            .CountAsync();
        var repurchaseRate = totalCustomers > 0 ? Math.Round((double)repeatCustomers / totalCustomers * 100, 1) : 0;
        var totalCustomerCount = await _db.Customers.CountAsync(c => c.TenantId == tenantId);

        // Revenue change
        var revenueChange = prevRevenue > 0 ? Math.Round(((double)currentRevenue - (double)prevRevenue) / (double)prevRevenue * 100, 1) : 0;
        var appointmentChange = prevAppointments > 0 ? Math.Round((double)(currentAppointments - prevAppointments) / prevAppointments * 100, 1) : 0;
        var dailyAvg = (endDate - startDate).Days > 0 ? Math.Round((double)currentAppointments / ((endDate - startDate).Days + 1), 1) : currentAppointments;

        return ApiResponse.Success(new
        {
            revenue = new
            {
                value = currentRevenue,
                change = revenueChange,
                prevValue = prevRevenue,
                label = "本月营业额"
            },
            appointments = new
            {
                value = currentAppointments,
                change = appointmentChange,
                dailyAvg,
                label = "本月预约数"
            },
            newCustomers = new
            {
                value = newCustomers,
                totalCustomers = totalCustomerCount,
                label = "新增客户"
            },
            repurchaseRate = new
            {
                value = repurchaseRate,
                label = "客户复购率"
            }
        });
    }

    public async Task<ApiResponse> GetRevenueTrend(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);

        var reservations = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= startDate && r.AppointmentDate <= endDate && r.Status == 3)
            .ToListAsync();

        var trend = Enumerable.Range(0, (endDate - startDate).Days + 1)
            .Select(d =>
            {
                var date = startDate.AddDays(d);
                return new
                {
                    date = date.ToString("yyyy-MM-dd"),
                    revenue = reservations.Where(r => r.AppointmentDate == date).Sum(r => r.TotalPrice),
                    count = reservations.Count(r => r.AppointmentDate == date)
                };
            }).ToList();

        return ApiResponse.Success(new
        {
            labels = trend.Select(t => t.date),
            revenue = trend.Select(t => t.revenue),
            count = trend.Select(t => t.count)
        });
    }

    public async Task<ApiResponse> GetAppointmentDistribution(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);

        var items = await _db.ReservationItems
            .Where(i => i.TenantId == tenantId && i.CreateTime >= startDate && i.CreateTime <= endDate.AddDays(1))
            .ToListAsync();

        var distribution = Enumerable.Range(9, 12).Select(h =>
        {
            var hour = $"{h:D2}:00";
            var count = items.Count(i => i.StartTime.StartsWith($"{h:D2}"));
            return new { hour, count };
        }).ToList();

        return ApiResponse.Success(new
        {
            labels = distribution.Select(d => d.hour),
            data = distribution.Select(d => d.count)
        });
    }

    public async Task<ApiResponse> GetServiceDistribution(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);

        var items = await _db.ReservationItems
            .Where(i => i.TenantId == tenantId && i.CreateTime >= startDate && i.CreateTime <= endDate.AddDays(1))
            .ToListAsync();

        var serviceItems = await _db.ServiceItems.Where(s => s.TenantId == tenantId).ToListAsync();
        var categories = await _db.ServiceCategories.Where(c => c.TenantId == tenantId).ToListAsync();

        var catRevenue = items
            .GroupBy(i =>
            {
                var si = serviceItems.FirstOrDefault(s => s.Id == i.ServiceItemId);
                return si?.CategoryId ?? 0;
            })
            .Select(g =>
            {
                var cat = categories.FirstOrDefault(c => c.Id == g.Key);
                return new
                {
                    name = cat?.Name ?? "未分类",
                    value = g.Sum(i => i.Price),
                    count = g.Count()
                };
            })
            .OrderByDescending(s => s.value)
            .ToList();

        var total = catRevenue.Sum(c => c.value);
        return ApiResponse.Success(new
        {
            categories = catRevenue.Select(c => new
            {
                c.name,
                percent = total > 0 ? Math.Round(c.value / total * 100, 1) : 0,
                c.value,
                c.count
            })
        });
    }

    public async Task<ApiResponse> GetEmployeeRanking(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);

        var staff = await _db.Staff.Where(s => s.TenantId == tenantId && s.Status == 1).ToListAsync();
        var items = await _db.ReservationItems
            .Where(i => i.TenantId == tenantId && i.StaffId != null && i.CreateTime >= startDate && i.CreateTime <= endDate.AddDays(1))
            .ToListAsync();
        var completedReservations = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= startDate && r.AppointmentDate <= endDate && r.Status == 3)
            .ToListAsync();
        var totalReservations = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= startDate && r.AppointmentDate <= endDate && r.Status != 4)
            .ToListAsync();

        var ranking = staff.Select(s =>
        {
            var staffItems = items.Where(i => i.StaffId == s.Id).ToList();
            var revenue = staffItems.Sum(i => i.Price);
            var serviceCount = staffItems.Count;
            var completionRate = totalReservations.Count > 0 ? (int)((double)completedReservations.Count / totalReservations.Count * 100) : 0;

            return new
            {
                s.Id,
                s.Name,
                s.Title,
                color = GetStaffColor(s.Id),
                revenue,
                serviceCount,
                completionRate = Math.Min(completionRate, 100)
            };
        })
        .OrderByDescending(r => r.revenue)
        .ToList();

        return ApiResponse.Success(ranking);
    }

    private static string GetStaffColor(long id)
    {
        var colors = new[] { "#6366f1", "#3b82f6", "#10b981", "#f59e0b", "#ef4444", "#8b5cf6" };
        return colors[id % colors.Length];
    }
}