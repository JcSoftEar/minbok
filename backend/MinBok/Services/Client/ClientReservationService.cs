using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Client;

public class ClientReservationService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ClientReservationService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    /// <summary>获取当前登录客户的 ID（从 JWT claim client_id 取）</summary>
    private static long GetClientId(ClaimsPrincipal user)
    {
        var claim = user.FindFirst("client_id");
        if (claim == null || !long.TryParse(claim.Value, out var id))
            throw new InvalidOperationException("Client ID not found in token");
        return id;
    }

    public async Task<ApiResponse> GetMyReservations(ClaimsPrincipal user, byte? status)
    {
        var clientId = GetClientId(user);
        var tenantId = TenantId;

        var q = _db.Reservations.Where(r => r.TenantId == tenantId && r.CustomerId == clientId);

        if (status.HasValue)
            q = q.Where(r => r.Status == status.Value);

        var list = await q
            .OrderByDescending(r => r.CreateTime)
            .Select(r => new
            {
                r.Id,
                r.StoreId,
                StoreName = _db.Stores.Where(s => s.Id == r.StoreId).Select(s => s.StoreName).FirstOrDefault(),
                r.Status,
                r.AppointmentDate,
                r.TotalPrice,
                r.TotalDuration,
                r.Remark,
                r.CreateTime,
                Items = _db.ReservationItems
                    .Where(i => i.ReservationId == r.Id)
                    .Select(i => new
                    {
                        i.Id,
                        i.ServiceItemId,
                        ServiceItemName = _db.ServiceItems
                            .Where(si => si.Id == i.ServiceItemId)
                            .Select(si => si.Name)
                            .FirstOrDefault(),
                        i.StaffId,
                        StaffName = _db.Staff
                            .Where(st => st.Id == i.StaffId)
                            .Select(st => st.Name)
                            .FirstOrDefault(),
                        i.StartTime,
                        i.EndTime,
                        i.Price,
                        i.Duration,
                        i.Status
                    })
                    .ToList()
            })
            .ToListAsync();

        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> GetDetail(ClaimsPrincipal user, long id)
    {
        var clientId = GetClientId(user);
        var tenantId = TenantId;

        var reservation = await _db.Reservations
            .AsNoTracking()
            .Where(r => r.Id == id && r.TenantId == tenantId && r.CustomerId == clientId)
            .Select(r => new
            {
                r.Id,
                r.StoreId,
                StoreName = _db.Stores.Where(s => s.Id == r.StoreId).Select(s => s.StoreName).FirstOrDefault(),
                r.CustomerName,
                r.CustomerPhone,
                r.Status,
                r.AppointmentDate,
                r.TotalPrice,
                r.TotalDuration,
                r.CancelReason,
                r.CancelBy,
                r.Remark,
                r.CreateTime,
                r.ConfirmTime,
                r.ArriveTime,
                r.CompleteTime,
                r.CancelTime,
                Items = _db.ReservationItems
                    .Where(i => i.ReservationId == r.Id)
                    .Select(i => new
                    {
                        i.Id,
                        i.ServiceItemId,
                        ServiceItemName = _db.ServiceItems
                            .Where(si => si.Id == i.ServiceItemId)
                            .Select(si => si.Name)
                            .FirstOrDefault(),
                        i.StaffId,
                        StaffName = _db.Staff
                            .Where(st => st.Id == i.StaffId)
                            .Select(st => st.Name)
                            .FirstOrDefault(),
                        i.StartTime,
                        i.EndTime,
                        i.Price,
                        i.Duration,
                        i.Status
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (reservation == null)
            return ApiResponse.Error("预约不存在", 404);

        return ApiResponse.Success(reservation);
    }

    public async Task<ApiResponse> Create(ClaimsPrincipal user, CreateReservationRequest request)
    {
        var clientId = GetClientId(user);
        var tenantId = TenantId;

        if (request.Items.Count == 0)
            return ApiResponse.Error("请至少选择一个服务项目", 400);

        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("商家不存在", 400);

        if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < ChinaTime.Now)
            return ApiResponse.Error($"商家套餐已于 {tenant.PackageExpireTime.Value:yyyy-MM-dd} 到期", 410);

        if (tenant.MonthOrderLimit > 0)
        {
            var now = ChinaTime.Now;
            var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = monthStart.AddMonths(1);
            var monthOrderCount = await _db.Reservations
                .CountAsync(r => r.TenantId == tenantId
                    && r.CreateTime >= monthStart
                    && r.CreateTime < monthEnd);
            if (monthOrderCount >= tenant.MonthOrderLimit)
                return ApiResponse.Error($"本月预约数已达上限（{tenant.MonthOrderLimit}个）", 400);
        }

        decimal totalPrice = 0;
        int totalDuration = 0;
        var validatedItems = new List<(CreateReservationItemRequest req, ServiceItem serviceItem, string endTime)>();

        foreach (var item in request.Items)
        {
            if (item.ServiceItemId <= 0)
                return ApiResponse.Error("请选择有效的服务项目", 400);

            var serviceItem = await _db.ServiceItems
                .FirstOrDefaultAsync(si => si.Id == item.ServiceItemId && si.TenantId == tenantId);
            if (serviceItem == null || serviceItem.Status == 0)
                return ApiResponse.Error("服务项目不存在或已下架", 400);

            if (!TimeOnly.TryParse(item.StartTime, out var start))
                return ApiResponse.Error($"时间格式错误: {item.StartTime}", 400);

            var end = start.AddMinutes(serviceItem.Duration);
            var endStr = end.ToString("HH:mm");

            totalPrice += serviceItem.Price;
            totalDuration += serviceItem.Duration;
            validatedItems.Add((item, serviceItem, endStr));
        }

        var customer = await _db.Customers.FindAsync(clientId);
        if (customer == null)
            return ApiResponse.Error("客户信息不存在", 404);

        // 事务 + Serializable 隔离级别，防止并发冲突（幻读）
        await using var tx = await _db.Database.BeginTransactionAsync(global::System.Data.IsolationLevel.Serializable);

        // 在事务内重新检查冲突（保证原子性）
        foreach (var (req, _, endStr) in validatedItems)
        {
            if (req.StaffId == null || req.StaffId <= 0)
                continue;

            var conflict = await _db.ReservationItems
                .Where(ri => ri.TenantId == tenantId
                    && ri.StaffId == req.StaffId
                    && ri.StartTime.CompareTo(endStr) < 0
                    && ri.EndTime.CompareTo(req.StartTime) > 0
                    && ri.Status != 3
                    && ri.Status != 4)
                .Join(_db.Reservations.Where(r => r.TenantId == tenantId
                    && r.AppointmentDate.Date == request.AppointmentDate.Date
                    && r.Status != 3 && r.Status != 4),
                    ri => ri.ReservationId,
                    r => r.Id,
                    (ri, r) => ri)
                .AnyAsync();

            if (conflict)
                return ApiResponse.Error("该时段已被预约", 400);
        }

        var reservation = new Reservation
        {
            TenantId = tenantId,
            StoreId = request.StoreId,
            CustomerId = clientId,
            CustomerName = string.IsNullOrWhiteSpace(request.CustomerName) ? customer.Name : request.CustomerName,
            CustomerPhone = string.IsNullOrWhiteSpace(request.CustomerPhone) ? customer.Phone : request.CustomerPhone,
            Status = 0,
            AppointmentDate = request.AppointmentDate,
            TotalPrice = totalPrice,
            TotalDuration = totalDuration,
            Remark = request.Remark,
            CreateTime = ChinaTime.Now
        };

        _db.Reservations.Add(reservation);
        await _db.SaveChangesAsync();

        foreach (var (req, serviceItem, endStr) in validatedItems)
        {
            _db.ReservationItems.Add(new ReservationItem
            {
                TenantId = tenantId,
                ReservationId = reservation.Id,
                ServiceItemId = req.ServiceItemId,
                StaffId = req.StaffId,
                StartTime = req.StartTime,
                EndTime = endStr,
                Price = serviceItem.Price,
                Duration = serviceItem.Duration,
                Status = 0,
                CreateTime = ChinaTime.Now
            });
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return ApiResponse.Success(new { reservation.Id }, "预约提交成功，等待商家确认");
    }

    public async Task<ApiResponse> Cancel(ClaimsPrincipal user, long id, CancelReservationRequest request)
    {
        var clientId = GetClientId(user);
        var tenantId = TenantId;

        var reservation = await _db.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId && r.CustomerId == clientId);
        if (reservation == null)
            return ApiResponse.Error("预约不存在", 404);

        if (reservation.Status >= 3)
            return ApiResponse.Error("当前状态不允许取消", 400);

        reservation.Status = 4;
        reservation.CancelReason = request.Reason;
        reservation.CancelBy = "customer";
        reservation.CancelTime = ChinaTime.Now;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "已取消");
    }

    public async Task<ApiResponse> Reschedule(ClaimsPrincipal user, long id, ClientRescheduleRequest request)
    {
        var clientId = GetClientId(user);
        var tenantId = TenantId;

        var reservation = await _db.Reservations
            .Include(r => r.ReservationItems)
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId && r.CustomerId == clientId);
        if (reservation == null)
            return ApiResponse.Error("预约不存在", 404);

        if (reservation.Status >= 3)
            return ApiResponse.Error("当前状态不允许修改时间", 400);

        reservation.AppointmentDate = request.AppointmentDate;

        if (!string.IsNullOrWhiteSpace(request.StartTime))
        {
            foreach (var item in reservation.ReservationItems ?? new List<ReservationItem>())
            {
                var start = TimeOnly.Parse(request.StartTime);
                item.StartTime = request.StartTime;
                item.EndTime = start.AddMinutes(item.Duration).ToString("HH:mm");
            }
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "修改成功");
    }
}
