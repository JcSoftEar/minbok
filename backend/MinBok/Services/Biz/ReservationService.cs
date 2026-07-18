using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class ReservationService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ReservationService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(ReservationQuery query)
    {
        var tenantId = TenantId;
        var q = _db.Reservations.Where(r => r.TenantId == tenantId);

        if (query.StoreId.HasValue)
            q = q.Where(r => r.StoreId == query.StoreId.Value);
        if (query.CustomerId.HasValue)
            q = q.Where(r => r.CustomerId == query.CustomerId.Value);
        if (!string.IsNullOrWhiteSpace(query.CustomerPhone))
            q = q.Where(r => r.CustomerPhone.Contains(query.CustomerPhone));
        if (query.Status.HasValue)
            q = q.Where(r => r.Status == query.Status.Value);
        if (query.DateFrom.HasValue)
            q = q.Where(r => r.AppointmentDate >= query.DateFrom.Value);
        if (query.DateTo.HasValue)
            q = q.Where(r => r.AppointmentDate <= query.DateTo.Value);

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(r => r.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(r => new
            {
                r.Id,
                r.StoreId,
                StoreName = _db.Stores.Where(s => s.Id == r.StoreId).Select(s => s.StoreName).FirstOrDefault(),
                r.CustomerId,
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
                Items = _db.ReservationItems.Where(i => i.ReservationId == r.Id).Select(i => new
                {
                    i.Id,
                    i.ServiceItemId,
                    ServiceItemName = _db.ServiceItems.Where(si => si.Id == i.ServiceItemId).Select(si => si.Name).FirstOrDefault(),
                    i.StaffId,
                    StaffName = _db.Staff.Where(st => st.Id == i.StaffId).Select(st => st.Name).FirstOrDefault(),
                    i.StartTime,
                    i.EndTime,
                    i.Price,
                    i.Duration,
                    i.Status
                }).ToList()
            })
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateReservationRequest request)
    {
        var tenantId = TenantId;

        if (request.Items.Count == 0)
            return ApiResponse.Error("请至少选择一个服务项目", 400);

        // Validate each item
        decimal totalPrice = 0;
        int totalDuration = 0;
        var validatedItems = new List<(CreateReservationItemRequest req, ServiceItem serviceItem)>();

        foreach (var item in request.Items)
        {
            if (item.ServiceItemId <= 0)
                return ApiResponse.Error("请选择有效的服务项目", 400);

            var serviceItem = await _db.ServiceItems
                .FirstOrDefaultAsync(si => si.Id == item.ServiceItemId && si.TenantId == tenantId);
            if (serviceItem == null || serviceItem.Status == 0)
                return ApiResponse.Error($"服务项目不存在或已禁用", 400);

            // Validate staff if specified
            if (item.StaffId.HasValue)
            {
                var staffExists = await _db.Staff
                    .AnyAsync(s => s.Id == item.StaffId.Value && s.TenantId == tenantId && s.Status == 1);
                if (!staffExists)
                    return ApiResponse.Error("员工不存在或已禁用", 400);
            }

            totalPrice += serviceItem.Price;
            totalDuration += serviceItem.Duration;
            validatedItems.Add((item, serviceItem));
        }

        // Validate time format and calculate end times
        var itemDetails = new List<(CreateReservationItemRequest req, ServiceItem serviceItem, string endTime)>();
        foreach (var (req, serviceItem) in validatedItems)
        {
            if (!TimeOnly.TryParse(req.StartTime, out var start))
                return ApiResponse.Error($"时间格式错误: {req.StartTime}", 400);

            var end = start.AddMinutes(serviceItem.Duration);
            var endStr = end.ToString("HH:mm");

            itemDetails.Add((req, serviceItem, endStr));
        }

        // Conflict detection: check staff availability
        var conflictError = await CheckConflict(tenantId, request.AppointmentDate, itemDetails);
        if (conflictError != null)
            return conflictError;

        var reservation = new Reservation
        {
            TenantId = tenantId,
            StoreId = request.StoreId,
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName,
            CustomerPhone = request.CustomerPhone,
            Status = 0, // Pending
            AppointmentDate = request.AppointmentDate,
            TotalPrice = totalPrice,
            TotalDuration = totalDuration,
            Remark = request.Remark,
            CreateTime = DateTime.UtcNow
        };

        _db.Reservations.Add(reservation);
        await _db.SaveChangesAsync();

        // Create reservation items
        foreach (var (req, serviceItem, endTime) in itemDetails)
        {
            _db.ReservationItems.Add(new ReservationItem
            {
                TenantId = tenantId,
                ReservationId = reservation.Id,
                ServiceItemId = req.ServiceItemId,
                StaffId = req.StaffId,
                StartTime = req.StartTime,
                EndTime = endTime,
                Price = serviceItem.Price,
                Duration = serviceItem.Duration,
                Status = 0, // Pending
                CreateTime = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();

        return ApiResponse.Success(new { reservation.Id }, "预约创建成功，等待确认");
    }

    public async Task<ApiResponse> Confirm(long id, ConfirmReservationRequest request)
    {
        var tenantId = TenantId;
        var reservation = await _db.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId);
        if (reservation == null)
            return ApiResponse.Error("预约不存在", 404);
        if (reservation.Status != 0)
            return ApiResponse.Error("当前状态不允许确认", 400);

        // Validate and prepare each item
        var confirmDetails = new List<(ConfirmItemRequest req, ReservationItem item, ServiceItem serviceItem, string endTime)>();

        foreach (var confirmItem in request.Items)
        {
            var item = await _db.ReservationItems
                .FirstOrDefaultAsync(i => i.Id == confirmItem.ItemId && i.ReservationId == id);
            if (item == null)
                return ApiResponse.Error("预约项目不存在", 404);

            // Validate staff
            if (!confirmItem.StaffId.HasValue)
                return ApiResponse.Error("请为所有项目选择员工", 400);

            var staffExists = await _db.Staff
                .AnyAsync(s => s.Id == confirmItem.StaffId.Value && s.TenantId == tenantId && s.Status == 1);
            if (!staffExists)
                return ApiResponse.Error("员工不存在或已禁用", 400);

            // Validate time
            if (!TimeOnly.TryParse(confirmItem.StartTime, out var start))
                return ApiResponse.Error($"时间格式错误: {confirmItem.StartTime}", 400);

            // Get service item for duration
            var serviceItem = await _db.ServiceItems.FindAsync(item.ServiceItemId);
            if (serviceItem == null)
                return ApiResponse.Error("服务项目不存在", 400);

            var end = start.AddMinutes(serviceItem.Duration);
            var endStr = end.ToString("HH:mm");

            confirmDetails.Add((confirmItem, item, serviceItem, endStr));
        }

        // Conflict detection
        foreach (var (confirmItem, item, serviceItem, endStr) in confirmDetails)
        {
            var overlapping = await _db.ReservationItems
                .Where(i => i.TenantId == tenantId
                    && i.Id != confirmItem.ItemId
                    && i.StaffId == confirmItem.StaffId
                    && i.Status >= 0 && i.Status <= 1 // Pending/Confirmed
                    && i.StartTime.CompareTo(endStr) < 0
                    && endStr.CompareTo(i.StartTime) > 0)
                .Join(_db.Reservations,
                    ri => ri.ReservationId,
                    r => r.Id,
                    (ri, r) => new { ri, r })
                .Where(j => j.r.AppointmentDate.Date == reservation.AppointmentDate.Date)
                .AnyAsync();

            if (overlapping)
            {
                var staffName = await _db.Staff
                    .Where(s => s.Id == confirmItem.StaffId)
                    .Select(s => s.Name)
                    .FirstOrDefaultAsync();
                return ApiResponse.Error($"员工「{staffName}」在该时间段已有预约", 400);
            }
        }

        // Apply confirmed values
        foreach (var (confirmItem, item, serviceItem, endStr) in confirmDetails)
        {
            item.StaffId = confirmItem.StaffId;
            item.StartTime = confirmItem.StartTime;
            item.EndTime = endStr;
            item.Status = 1; // Confirmed
        }

        reservation.Status = 1; // Confirmed
        reservation.ConfirmTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "已确认");
    }

    public async Task<ApiResponse> MarkArrived(long id)
    {
        var tenantId = TenantId;
        var reservation = await _db.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId);
        if (reservation == null)
            return ApiResponse.Error("预约不存在", 404);
        if (reservation.Status != 1)
            return ApiResponse.Error("当前状态不允许操作", 400);

        reservation.Status = 2; // Arrived
        reservation.ArriveTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "已标记为已上门");
    }

    public async Task<ApiResponse> Complete(long id)
    {
        var tenantId = TenantId;
        var reservation = await _db.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId);
        if (reservation == null)
            return ApiResponse.Error("预约不存在", 404);
        if (reservation.Status != 2)
            return ApiResponse.Error("当前状态不允许操作", 400);

        reservation.Status = 3; // Completed
        reservation.CompleteTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "已完成");
    }

    public async Task<ApiResponse> Cancel(long id, CancelReservationRequest request)
    {
        var tenantId = TenantId;
        var reservation = await _db.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId);
        if (reservation == null)
            return ApiResponse.Error("预约不存在", 404);
        if (reservation.Status >= 3) // Completed or already cancelled
            return ApiResponse.Error("当前状态不允许取消", 400);

        reservation.Status = 4; // Cancelled
        reservation.CancelReason = request.Reason;
        reservation.CancelBy = request.CancelBy;
        reservation.CancelTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "已取消");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var reservation = await _db.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId);
        if (reservation == null)
            return ApiResponse.Error("预约不存在", 404);
        if (reservation.Status == 1 || reservation.Status == 2)
            return ApiResponse.Error("已确认或已上门的预约不能删除，请先取消", 400);

        // Delete items first
        var items = await _db.ReservationItems.Where(i => i.ReservationId == id).ToListAsync();
        _db.ReservationItems.RemoveRange(items);
        _db.Reservations.Remove(reservation);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "删除成功");
    }

    /// <summary>Conflict detection: check if staff are available for the requested time slots</summary>
    private async Task<ApiResponse?> CheckConflict(
        long tenantId,
        DateTime appointmentDate,
        List<(CreateReservationItemRequest req, ServiceItem serviceItem, string endTime)> items)
    {
        foreach (var (req, _, endTime) in items)
        {
            if (!req.StaffId.HasValue) continue; // Staff not assigned yet, skip conflict check

            // Check if this staff has any confirmed reservation overlapping this time slot
            var overlapping = await _db.ReservationItems
                .Where(i => i.TenantId == tenantId
                    && i.StaffId == req.StaffId
                    && i.Status >= 0 && i.Status <= 2 // Pending/Confirmed/Arrived
                    && i.StartTime.CompareTo(endTime) < 0
                    && endTime.CompareTo(i.StartTime) > 0)
                .Join(_db.Reservations,
                    item => item.ReservationId,
                    r => r.Id,
                    (item, r) => new { item, r })
                .Where(j => j.r.AppointmentDate.Date == appointmentDate.Date)
                .Select(j => j.item.Id)
                .AnyAsync();

            if (overlapping)
            {
                var staffName = await _db.Staff
                    .Where(s => s.Id == req.StaffId)
                    .Select(s => s.Name)
                    .FirstOrDefaultAsync();
                return ApiResponse.Error($"员工「{staffName}」在该时间段已有预约", 400);
            }
        }

        return null;
    }
}
