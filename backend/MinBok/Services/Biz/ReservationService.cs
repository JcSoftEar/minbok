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
    private readonly MemberConsumptionService _memberConsumptionService;

    public ReservationService(AppDbContext db, TenantContext tenantContext, MemberConsumptionService memberConsumptionService)
    {
        _db = db;
        _tenantContext = tenantContext;
        _memberConsumptionService = memberConsumptionService;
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

        // Check tenant monthly order limit
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 400);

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
            Status = 1, // Auto-confirmed for merchant-created reservations
            AppointmentDate = request.AppointmentDate,
            TotalPrice = totalPrice,
            TotalDuration = totalDuration,
            Remark = request.Remark,
            ConfirmTime = ChinaTime.Now,
            CreateTime = ChinaTime.Now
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
                Status = 1, // Auto-confirmed
                CreateTime = ChinaTime.Now
            });
        }

        await _db.SaveChangesAsync();

        return ApiResponse.Success(new { reservation.Id }, "预约创建成功");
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

        // items 为空时（前端详情页直接确认），自动确认该预约全部项目，沿用已有员工与时间
        List<(long itemId, long? staffId, string startTime)> targets;
        if (request.Items.Count == 0)
        {
            targets = (await _db.ReservationItems
                .Where(i => i.ReservationId == id)
                .Select(i => new { i.Id, i.StaffId, i.StartTime })
                .ToListAsync())
                .Select(i => (i.Id, i.StaffId, i.StartTime))
                .ToList();
        }
        else
        {
            targets = request.Items.Select(i => (i.ItemId, i.StaffId, i.StartTime)).ToList();
        }

        // Validate and prepare each item
        var confirmDetails = new List<(long itemId, long? staffId, string startStr, string endStr, ReservationItem item)>();

        foreach (var (itemId, staffId, startTime) in targets)
        {
            var item = await _db.ReservationItems
                .FirstOrDefaultAsync(i => i.Id == itemId && i.ReservationId == id);
            if (item == null)
                return ApiResponse.Error("预约项目不存在", 404);

            // Validate staff (only if specified - free tier tenants have no staff management)
            if (staffId.HasValue)
            {
                var staffExists = await _db.Staff
                    .AnyAsync(s => s.Id == staffId.Value && s.TenantId == tenantId && s.Status == 1);
                if (!staffExists)
                    return ApiResponse.Error("员工不存在或已禁用", 400);
            }

            // Validate time
            if (!TimeOnly.TryParse(startTime, out var start))
                return ApiResponse.Error($"时间格式错误: {startTime}", 400);

            // Get service item for duration
            var serviceItem = await _db.ServiceItems
                .FirstOrDefaultAsync(s => s.Id == item.ServiceItemId && s.TenantId == tenantId);
            if (serviceItem == null)
                return ApiResponse.Error("服务项目不存在", 400);

            var startStr = start.ToString("HH:mm");
            var endStr = start.AddMinutes(serviceItem.Duration).ToString("HH:mm");

            confirmDetails.Add((itemId, staffId, startStr, endStr, item));
        }

        // Conflict detection
        foreach (var (itemId, staffId, startStr, endStr, _) in confirmDetails)
        {
            // 基于员工冲突检测（指定了员工时）
            if (staffId.HasValue)
            {
                var staffOverlap = await _db.ReservationItems
                    .Where(i => i.TenantId == tenantId
                        && i.Id != itemId
                        && i.StaffId == staffId
                        && (i.Status == 1 || i.Status == 2) // Confirmed/Arrived 才占用时间
                        && i.StartTime.CompareTo(endStr) < 0
                        && startStr.CompareTo(i.EndTime) < 0)
                    .Join(_db.Reservations,
                        ri => ri.ReservationId,
                        r => r.Id,
                        (ri, r) => new { ri, r })
                    .Where(j => j.r.AppointmentDate.Date == reservation.AppointmentDate.Date)
                    .AnyAsync();

                if (staffOverlap)
                {
                    var staffName = await _db.Staff
                        .Where(s => s.Id == staffId)
                        .Select(s => s.Name)
                        .FirstOrDefaultAsync();
                    return ApiResponse.Error($"员工「{staffName}」在该时间段已有预约", 400);
                }
            }

            // 基于门店冲突检测（同门店同时段不能有两个审批通过的预约）
            var storeOverlap = await _db.ReservationItems
                .Where(i => i.TenantId == tenantId
                    && i.Id != itemId
                    && (i.Status == 1 || i.Status == 2) // Confirmed/Arrived 才占用时间
                    && i.StartTime.CompareTo(endStr) < 0
                    && startStr.CompareTo(i.EndTime) < 0)
                .Join(_db.Reservations,
                    ri => ri.ReservationId,
                    r => r.Id,
                    (ri, r) => new { ri, r })
                .Where(j => j.r.AppointmentDate.Date == reservation.AppointmentDate.Date
                    && j.r.StoreId == reservation.StoreId)
                .AnyAsync();

            if (storeOverlap)
            {
                return ApiResponse.Error("该时间段门店已有其他审批通过的预约，请调整时间", 400);
            }
        }

        // Apply confirmed values
        foreach (var (itemId, staffId, startStr, endStr, item) in confirmDetails)
        {
            item.StaffId = staffId;
            item.StartTime = startStr;
            item.EndTime = endStr;
            item.Status = 1; // Confirmed
        }

        reservation.Status = 1; // Confirmed
        reservation.ConfirmTime = ChinaTime.Now;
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
        reservation.ArriveTime = ChinaTime.Now;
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
        reservation.CompleteTime = ChinaTime.Now;

        // Auto accumulate points and consume stats for linked member
        await _memberConsumptionService.OnReservationCompletedAsync(reservation, null, null);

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
        reservation.CancelTime = ChinaTime.Now;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "已取消");
    }

    public async Task<ApiResponse> Postpone(long id, PostponeReservationRequest request)
    {
        var tenantId = TenantId;
        var reservation = await _db.Reservations
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId);
        if (reservation == null)
            return ApiResponse.Error("预约不存在", 404);
        if (reservation.Status >= 3) // Completed or already cancelled
            return ApiResponse.Error("当前状态不允许延期", 400);

        var newDate = request.AppointmentDate.Date;

        if (newDate < ChinaTime.Now.Date)
            return ApiResponse.Error("不能延期到过去日期", 400);

        // 批量预加载该预约全部项目与服务项目，避免逐项查询（N+1）
        var reservationItems = await _db.ReservationItems
            .Where(i => i.ReservationId == id)
            .ToListAsync();
        var serviceItems = await _db.ServiceItems
            .Where(s => s.TenantId == tenantId)
            .ToDictionaryAsync(s => s.Id);

        // 校验请求中的项目并规范化时间（HH:mm）
        var planned = new List<(PostponeItemRequest req, ReservationItem item, string startStr, string endStr)>();
        foreach (var req in request.Items)
        {
            var item = reservationItems.FirstOrDefault(i => i.Id == req.ItemId);
            if (item == null)
                return ApiResponse.Error("预约项目不存在", 404);

            if (!TimeOnly.TryParse(req.StartTime, out var start))
                return ApiResponse.Error($"时间格式错误: {req.StartTime}", 400);

            if (!serviceItems.TryGetValue(item.ServiceItemId, out var serviceItem))
                return ApiResponse.Error("服务项目不存在", 400);

            var startStr = start.ToString("HH:mm");
            var endStr = start.AddMinutes(serviceItem.Duration).ToString("HH:mm");
            planned.Add((req, item, startStr, endStr));
        }

        // 事务 + Serializable 隔离级别，防止冲突检测与保存之间出现 TOCTOU 竞态
        await using var tx = await _db.Database.BeginTransactionAsync(global::System.Data.IsolationLevel.Serializable);

        // 记录本次在途变更的项目，用于同预约内项目间互查重叠
        var inFlight = new List<(string startStr, string endStr)>();
        var inFlightIds = new HashSet<long>();

        foreach (var (req, item, startStr, endStr) in planned)
        {
            // 同预约内其他项目的在途变更互查（避免 A、B 两项目改到重叠时段）
            foreach (var (s, e) in inFlight)
            {
                if (startStr.CompareTo(e) < 0 && s.CompareTo(endStr) < 0)
                    return ApiResponse.Error("该预约内项目时间互相重叠，请调整时间", 400);
            }

            // Conflict detection: staff
            if (item.StaffId.HasValue)
            {
                var staffOverlap = await _db.ReservationItems
                    .Where(i => i.TenantId == tenantId
                        && i.Id != req.ItemId
                        && !inFlightIds.Contains(i.Id)
                        && i.StaffId == item.StaffId
                        && (i.Status == 1 || i.Status == 2)
                        && i.StartTime.CompareTo(endStr) < 0
                        && startStr.CompareTo(i.EndTime) < 0)
                    .Join(_db.Reservations,
                        ri => ri.ReservationId,
                        r => r.Id,
                        (ri, r) => new { ri, r })
                    .Where(j => j.r.AppointmentDate.Date == newDate)
                    .AnyAsync();

                if (staffOverlap)
                {
                    var staffName = await _db.Staff
                        .Where(s => s.Id == item.StaffId)
                        .Select(s => s.Name)
                        .FirstOrDefaultAsync();
                    return ApiResponse.Error($"员工「{staffName}」在新日期该时间段已有预约", 400);
                }
            }

            // Conflict detection: store
            var storeOverlap = await _db.ReservationItems
                .Where(i => i.TenantId == tenantId
                    && i.Id != req.ItemId
                    && !inFlightIds.Contains(i.Id)
                    && (i.Status == 1 || i.Status == 2)
                    && i.StartTime.CompareTo(endStr) < 0
                    && startStr.CompareTo(i.EndTime) < 0)
                .Join(_db.Reservations,
                    ri => ri.ReservationId,
                    r => r.Id,
                    (ri, r) => new { ri, r })
                .Where(j => j.r.AppointmentDate.Date == newDate
                    && j.r.StoreId == reservation.StoreId)
                .AnyAsync();

            if (storeOverlap)
                return ApiResponse.Error("新日期该时间段门店已有其他预约，请调整时间", 400);

            // Apply new time
            item.StartTime = startStr;
            item.EndTime = endStr;
            item.UpdateTime = ChinaTime.Now;

            inFlight.Add((startStr, endStr));
            inFlightIds.Add(item.Id);
        }

        reservation.AppointmentDate = newDate;
        reservation.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return ApiResponse.Success(null, "已延期");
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

            // Check if this staff has any confirmed/arrived reservation overlapping this time slot
            // (Pending reservations don't occupy time until approved)
            var overlapping = await _db.ReservationItems
                .Where(i => i.TenantId == tenantId
                    && i.StaffId == req.StaffId
                    && (i.Status == 1 || i.Status == 2) // Confirmed/Arrived 才占用时间
                    && i.StartTime.CompareTo(endTime) < 0
                    && req.StartTime.CompareTo(i.EndTime) < 0)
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
