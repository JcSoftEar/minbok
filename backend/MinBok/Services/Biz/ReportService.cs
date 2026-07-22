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

    // ===== Additional Report Endpoints =====

    /// <summary>营收汇总（今日/本周/本月/本年 + 环比）</summary>
    public async Task<ApiResponse> GetRevenueSummary()
    {
        var tenantId = TenantId;
        var now = ChinaTime.Now;
        var today = now.Date;
        var weekStart = today.AddDays(-(int)now.DayOfWeek);
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var yearStart = new DateTime(today.Year, 1, 1);

        // 本期数据
        var todayRevenue = await GetRevenueInRange(tenantId, today, today);
        var weekRevenue = await GetRevenueInRange(tenantId, weekStart, today);
        var monthRevenue = await GetRevenueInRange(tenantId, monthStart, today);
        var yearRevenue = await GetRevenueInRange(tenantId, yearStart, today);

        // 上期数据（环比）
        var prevToday = today.AddDays(-1);
        var prevWeekStart = weekStart.AddDays(-7);
        var prevWeekEnd = weekStart.AddDays(-1);
        var prevMonthStart = monthStart.AddMonths(-1);
        var prevMonthEnd = monthStart.AddDays(-1);
        var prevYearStart = yearStart.AddYears(-1);
        var prevYearEnd = yearStart.AddDays(-1);

        var prevTodayRevenue = await GetRevenueInRange(tenantId, prevToday, prevToday);
        var prevWeekRevenue = await GetRevenueInRange(tenantId, prevWeekStart, prevWeekEnd);
        var prevMonthRevenue = await GetRevenueInRange(tenantId, prevMonthStart, prevMonthEnd);
        var prevYearRevenue = await GetRevenueInRange(tenantId, prevYearStart, prevYearEnd);

        return ApiResponse.Success(new
        {
            today = new
            {
                value = todayRevenue,
                change = CalcChange(todayRevenue, prevTodayRevenue),
                label = "今日营收"
            },
            week = new
            {
                value = weekRevenue,
                change = CalcChange(weekRevenue, prevWeekRevenue),
                label = "本周营收"
            },
            month = new
            {
                value = monthRevenue,
                change = CalcChange(monthRevenue, prevMonthRevenue),
                label = "本月营收"
            },
            year = new
            {
                value = yearRevenue,
                change = CalcChange(yearRevenue, prevYearRevenue),
                label = "本年营收"
            }
        });
    }

    /// <summary>营收趋势（按日/周/月聚合）</summary>
    public async Task<ApiResponse> GetRevenueTrendByGroup(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var groupBy = query.TimeRange == "year" ? "month" : "day";

        var reservations = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= startDate && r.AppointmentDate <= endDate && r.Status == 3)
            .ToListAsync();

        List<object> trend;
        if (groupBy == "month")
        {
            trend = reservations
                .GroupBy(r => new { r.AppointmentDate.Year, r.AppointmentDate.Month })
                .Select(g => new
                {
                    date = $"{g.Key.Year}-{g.Key.Month:D2}",
                    revenue = g.Sum(r => r.TotalPrice),
                    count = g.Count()
                } as object)
                .OrderBy(d => ((dynamic)d!).date)
                .ToList();
        }
        else
        {
            trend = Enumerable.Range(0, (endDate - startDate).Days + 1)
                .Select(d =>
                {
                    var date = startDate.AddDays(d);
                    return new
                    {
                        date = date.ToString("yyyy-MM-dd"),
                        revenue = reservations.Where(r => r.AppointmentDate == date).Sum(r => r.TotalPrice),
                        count = reservations.Count(r => r.AppointmentDate == date)
                    } as object;
                }).ToList();
        }

        return ApiResponse.Success(new
        {
            labels = trend.Select(t => ((dynamic)t!).date),
            revenue = trend.Select(t => ((dynamic)t!).revenue),
            count = trend.Select(t => ((dynamic)t!).count)
        });
    }

    /// <summary>收入来源分析（服务项目维度）</summary>
    public async Task<ApiResponse> GetRevenueByService(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);

        var items = await _db.ReservationItems
            .Where(i => i.TenantId == tenantId && i.CreateTime >= startDate && i.CreateTime <= endDate.AddDays(1))
            .ToListAsync();
        var serviceItems = await _db.ServiceItems
            .Where(s => s.TenantId == tenantId)
            .ToListAsync();

        var serviceRevenue = items
            .GroupBy(i => i.ServiceItemId)
            .Select(g =>
            {
                var si = serviceItems.FirstOrDefault(s => s.Id == g.Key);
                return new
                {
                    name = si?.Name ?? "已删除",
                    value = g.Sum(i => i.Price),
                    count = g.Count()
                };
            })
            .OrderByDescending(s => s.value)
            .ToList();

        var total = serviceRevenue.Sum(s => s.value);
        return ApiResponse.Success(new
        {
            items = serviceRevenue.Select(s => new
            {
                s.name,
                percent = total > 0 ? Math.Round(s.value / total * 100, 1) : 0,
                s.value,
                s.count
            }),
            total
        });
    }

    /// <summary>预约统计汇总</summary>
    public async Task<ApiResponse> GetAppointmentStats()
    {
        var tenantId = TenantId;
        var today = ChinaTime.Now.Date;

        var todayCount = await _db.Reservations
            .CountAsync(r => r.TenantId == tenantId && r.AppointmentDate == today && r.Status != 4);

        var pendingCount = await _db.Reservations
            .CountAsync(r => r.TenantId == tenantId && r.Status == 0);

        var confirmedCount = await _db.Reservations
            .CountAsync(r => r.TenantId == tenantId && r.Status == 1);

        var completedCount = await _db.Reservations
            .CountAsync(r => r.TenantId == tenantId && r.Status == 3);

        var cancelledCount = await _db.Reservations
            .CountAsync(r => r.TenantId == tenantId && r.Status == 4);

        return ApiResponse.Success(new
        {
            today = new { value = todayCount, label = "今日预约" },
            pending = new { value = pendingCount, label = "待确认" },
            confirmed = new { value = confirmedCount, label = "待服务" },
            completed = new { value = completedCount, label = "已完成" },
            cancelled = new { value = cancelledCount, label = "已取消" }
        });
    }

    /// <summary>预约趋势图数据</summary>
    public async Task<ApiResponse> GetAppointmentTrend(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);

        var reservations = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= startDate && r.AppointmentDate <= endDate)
            .ToListAsync();

        var trend = Enumerable.Range(0, (endDate - startDate).Days + 1)
            .Select(d =>
            {
                var date = startDate.AddDays(d);
                var dayReservations = reservations.Where(r => r.AppointmentDate == date).ToList();
                return new
                {
                    date = date.ToString("yyyy-MM-dd"),
                    total = dayReservations.Count,
                    completed = dayReservations.Count(r => r.Status == 3),
                    cancelled = dayReservations.Count(r => r.Status == 4)
                };
            }).ToList();

        return ApiResponse.Success(new
        {
            labels = trend.Select(t => t.date),
            total = trend.Select(t => t.total),
            completed = trend.Select(t => t.completed),
            cancelled = trend.Select(t => t.cancelled)
        });
    }

    /// <summary>热门服务项目TOP10</summary>
    public async Task<ApiResponse> GetHotServices(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);

        var items = await _db.ReservationItems
            .Where(i => i.TenantId == tenantId && i.CreateTime >= startDate && i.CreateTime <= endDate.AddDays(1))
            .ToListAsync();
        var serviceItems = await _db.ServiceItems
            .Where(s => s.TenantId == tenantId)
            .ToListAsync();

        var hotServices = items
            .GroupBy(i => i.ServiceItemId)
            .Select(g =>
            {
                var si = serviceItems.FirstOrDefault(s => s.Id == g.Key);
                return new
                {
                    name = si?.Name ?? "已删除",
                    categoryId = si?.CategoryId ?? 0,
                    count = g.Count(),
                    revenue = g.Sum(i => i.Price),
                    duration = g.Sum(i => i.Duration)
                };
            })
            .OrderByDescending(s => s.count)
            .Take(10)
            .ToList();

        var categories = await _db.ServiceCategories
            .Where(c => c.TenantId == tenantId)
            .ToListAsync();

        var result = hotServices.Select(s => new
        {
            s.name,
            categoryName = categories.FirstOrDefault(c => c.Id == s.categoryId)?.Name ?? "未分类",
            s.count,
            s.revenue,
            s.duration
        });

        return ApiResponse.Success(result);
    }

    /// <summary>客户消费排行</summary>
    public async Task<ApiResponse> GetCustomerRanking(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);

        var reservations = await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= startDate && r.AppointmentDate <= endDate && r.Status == 3 && r.CustomerId != null)
            .ToListAsync();

        var customerIds = reservations.Select(r => r.CustomerId!.Value).Distinct().ToList();
        var customers = await _db.Customers
            .Where(c => c.TenantId == tenantId && customerIds.Contains(c.Id))
            .ToListAsync();
        var customerMap = customers.ToDictionary(c => c.Id, c => c);

        var ranking = reservations
            .GroupBy(r => r.CustomerId!.Value)
            .Select(g =>
            {
                var customer = customerMap.GetValueOrDefault(g.Key);
                return new
                {
                    customerId = g.Key,
                    name = customer?.Name ?? "未知",
                    phone = customer?.Phone ?? "",
                    totalAmount = g.Sum(r => r.TotalPrice),
                    totalCount = g.Count(),
                    lastVisit = g.Max(r => r.AppointmentDate)
                };
            })
            .OrderByDescending(r => r.totalAmount)
            .Take(20)
            .ToList();

        return ApiResponse.Success(ranking);
    }

    /// <summary>新增客户趋势</summary>
    public async Task<ApiResponse> GetNewCustomerTrend(ReportQuery query)
    {
        var tenantId = TenantId;
        var startDate = GetStartDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);
        var endDate = GetEndDate(query.TimeRange ?? "30days", query.DateFrom, query.DateTo);

        var customers = await _db.Customers
            .Where(c => c.TenantId == tenantId && c.CreateTime >= startDate && c.CreateTime <= endDate.AddDays(1))
            .ToListAsync();

        var trend = Enumerable.Range(0, (endDate - startDate).Days + 1)
            .Select(d =>
            {
                var date = startDate.AddDays(d);
                return new
                {
                    date = date.ToString("yyyy-MM-dd"),
                    count = customers.Count(c => c.CreateTime.Date == date)
                };
            }).ToList();

        return ApiResponse.Success(new
        {
            labels = trend.Select(t => t.date),
            data = trend.Select(t => t.count)
        });
    }

    // ===== Helpers =====

    private async Task<decimal> GetRevenueInRange(long tenantId, DateTime start, DateTime end)
    {
        return await _db.Reservations
            .Where(r => r.TenantId == tenantId && r.AppointmentDate >= start && r.AppointmentDate <= end && r.Status == 3)
            .SumAsync(r => (decimal?)r.TotalPrice) ?? 0;
    }

    private static double CalcChange(decimal current, decimal previous)
    {
        if (previous == 0) return current > 0 ? 100 : 0;
        return Math.Round((double)(current - previous) / (double)previous * 100, 1);
    }
}