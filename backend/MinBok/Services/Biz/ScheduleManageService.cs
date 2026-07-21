using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class ScheduleManageService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ScheduleManageService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    // ===== ScheduleShift =====

    public async Task<ApiResponse> GetShifts(ScheduleShiftQuery query)
    {
        var q = _db.ScheduleShifts.Where(s => s.TenantId == TenantId);
        if (!string.IsNullOrEmpty(query.ShiftType))
            q = q.Where(s => s.ShiftType == query.ShiftType);

        var total = await q.CountAsync();
        var list = await q.OrderBy(s => s.Sort).ThenByDescending(s => s.CreateTime)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> GetAllShifts()
    {
        var list = await _db.ScheduleShifts
            .Where(s => s.TenantId == TenantId && s.Status == 1)
            .OrderBy(s => s.Sort).ToListAsync();
        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> CreateShift(CreateScheduleShiftRequest request)
    {
        var exists = await _db.ScheduleShifts.AnyAsync(s =>
            s.TenantId == TenantId && s.Name == request.Name);
        if (exists) return ApiResponse.Error("班次名称已存在", 400);

        var shift = new ScheduleShift
        {
            TenantId = TenantId,
            Name = request.Name,
            ShiftType = request.ShiftType,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Color = request.Color,
            Sort = request.Sort,
            CreateTime = ChinaTime.Now
        };
        _db.ScheduleShifts.Add(shift);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(shift, "新增成功");
    }

    public async Task<ApiResponse> UpdateShift(long id, UpdateScheduleShiftRequest request)
    {
        var shift = await _db.ScheduleShifts.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == TenantId);
        if (shift == null) return ApiResponse.Error("班次不存在", 404);

        if (request.Name != null) shift.Name = request.Name;
        if (request.ShiftType != null) shift.ShiftType = request.ShiftType;
        if (request.StartTime != null) shift.StartTime = request.StartTime;
        if (request.EndTime != null) shift.EndTime = request.EndTime;
        if (request.Color != null) shift.Color = request.Color;
        if (request.Sort.HasValue) shift.Sort = request.Sort.Value;
        if (request.Status.HasValue) shift.Status = request.Status.Value;
        shift.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> DeleteShift(long id)
    {
        var shift = await _db.ScheduleShifts.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == TenantId);
        if (shift == null) return ApiResponse.Error("班次不存在", 404);
        _db.ScheduleShifts.Remove(shift);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }

    // ===== StaffShift =====

    public async Task<ApiResponse> GetStaffShifts(StaffShiftQuery query)
    {
        var q = _db.StaffShifts.Where(s => s.TenantId == TenantId);
        if (query.StaffId.HasValue) q = q.Where(s => s.StaffId == query.StaffId.Value);
        if (query.ShiftId.HasValue) q = q.Where(s => s.ShiftId == query.ShiftId.Value);
        if (query.DateFrom.HasValue) q = q.Where(s => s.WorkDate >= query.DateFrom.Value);
        if (query.DateTo.HasValue) q = q.Where(s => s.WorkDate <= query.DateTo.Value);

        var total = await q.CountAsync();
        var list = await q.OrderByDescending(s => s.WorkDate).ThenBy(s => s.StaffId)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(s => new
            {
                s.Id, s.StaffId, s.ShiftId, s.WorkDate, s.Status, s.Remark, s.CreateTime,
                StaffName = _db.Staff.Where(st => st.Id == s.StaffId).Select(st => st.Name).FirstOrDefault(),
                ShiftName = _db.ScheduleShifts.Where(sh => sh.Id == s.ShiftId).Select(sh => sh.Name).FirstOrDefault(),
                ShiftType = _db.ScheduleShifts.Where(sh => sh.Id == s.ShiftId).Select(sh => sh.ShiftType).FirstOrDefault(),
                StartTime = _db.ScheduleShifts.Where(sh => sh.Id == s.ShiftId).Select(sh => sh.StartTime).FirstOrDefault(),
                EndTime = _db.ScheduleShifts.Where(sh => sh.Id == s.ShiftId).Select(sh => sh.EndTime).FirstOrDefault(),
            })
            .ToListAsync();
        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> GetWeekShifts(DateTime weekStart)
    {
        var weekEnd = weekStart.AddDays(6);
        var tenantId = TenantId;

        var staff = await _db.Staff.Where(s => s.TenantId == tenantId && s.Status == 1).ToListAsync();
        var shifts = await _db.ScheduleShifts.Where(s => s.TenantId == tenantId && s.Status == 1).ToListAsync();
        var staffShifts = await _db.StaffShifts
            .Where(s => s.TenantId == tenantId && s.WorkDate >= weekStart && s.WorkDate <= weekEnd)
            .ToListAsync();

        var result = staff.Select(st => new
        {
            st.Id, st.Name, st.Title,
            days = Enumerable.Range(0, 7).Select(d =>
            {
                var date = weekStart.AddDays(d);
                var ss = staffShifts.FirstOrDefault(s => s.StaffId == st.Id && s.WorkDate == date);
                return new
                {
                    date,
                    shiftId = ss?.ShiftId,
                    shiftName = ss != null ? shifts.Where(sh => sh.Id == ss.ShiftId).Select(sh => sh.Name).FirstOrDefault() : null,
                    shiftType = ss != null ? shifts.Where(sh => sh.Id == ss.ShiftId).Select(sh => sh.ShiftType).FirstOrDefault() : null,
                    startTime = ss != null ? shifts.Where(sh => sh.Id == ss.ShiftId).Select(sh => sh.StartTime).FirstOrDefault() : null,
                    endTime = ss != null ? shifts.Where(sh => sh.Id == ss.ShiftId).Select(sh => sh.EndTime).FirstOrDefault() : null,
                    status = ss?.Status,
                    staffShiftId = ss?.Id
                };
            }).ToList()
        }).ToList();

        return ApiResponse.Success(new { staff = result, shifts });
    }

    public async Task<ApiResponse> CreateStaffShift(CreateStaffShiftRequest request)
    {
        var exists = await _db.StaffShifts.AnyAsync(s =>
            s.TenantId == TenantId && s.StaffId == request.StaffId && s.WorkDate == request.WorkDate);
        if (exists) return ApiResponse.Error("该员工当天已有排班", 400);

        var shift = new StaffShift
        {
            TenantId = TenantId,
            StaffId = request.StaffId,
            ShiftId = request.ShiftId,
            WorkDate = request.WorkDate,
            Remark = request.Remark,
            CreateTime = ChinaTime.Now
        };
        _db.StaffShifts.Add(shift);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(shift, "新增成功");
    }

    public async Task<ApiResponse> UpdateStaffShift(long id, UpdateStaffShiftRequest request)
    {
        var shift = await _db.StaffShifts.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == TenantId);
        if (shift == null) return ApiResponse.Error("排班不存在", 404);
        if (request.ShiftId.HasValue) shift.ShiftId = request.ShiftId.Value;
        if (request.Status.HasValue) shift.Status = request.Status.Value;
        if (request.Remark != null) shift.Remark = request.Remark;
        shift.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> DeleteStaffShift(long id)
    {
        var shift = await _db.StaffShifts.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == TenantId);
        if (shift == null) return ApiResponse.Error("排班不存在", 404);
        _db.StaffShifts.Remove(shift);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }

    public async Task<ApiResponse> BatchCreateShifts(BatchCreateStaffShiftRequest request)
    {
        var tenantId = TenantId;
        var existing = await _db.StaffShifts
            .Where(s => s.TenantId == tenantId && s.WorkDate >= request.DateFrom && s.WorkDate <= request.DateTo)
            .Select(s => new { s.StaffId, s.WorkDate })
            .ToListAsync();

        var existingSet = existing.Select(e => $"{e.StaffId}-{e.WorkDate:yyyy-MM-dd}").ToHashSet();
        var newShifts = new List<StaffShift>();
        var now = ChinaTime.Now;

        foreach (var staffId in request.StaffIds)
        {
            for (var date = request.DateFrom; date <= request.DateTo; date = date.AddDays(1))
            {
                if (existingSet.Contains($"{staffId}-{date:yyyy-MM-dd}")) continue;
                if (request.RestDays.Contains((int)date.DayOfWeek)) continue;

                long? shiftId = request.FixedShiftId;
                if (request.Mode == "rotation" && request.RotationShiftIds.Count > 0)
                {
                    var dayIndex = (int)(date - request.DateFrom).TotalDays;
                    shiftId = request.RotationShiftIds[dayIndex % request.RotationShiftIds.Count];
                }
                if (shiftId == null) continue;

                newShifts.Add(new StaffShift
                {
                    TenantId = tenantId,
                    StaffId = staffId,
                    ShiftId = shiftId.Value,
                    WorkDate = date,
                    CreateTime = now
                });
            }
        }

        if (newShifts.Count == 0) return ApiResponse.Error("没有需要新增的排班", 400);
        _db.StaffShifts.AddRange(newShifts);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(new { count = newShifts.Count }, $"成功生成 {newShifts.Count} 条排班记录");
    }

    // ===== SwapRequest =====

    public async Task<ApiResponse> GetSwapRequests(SwapRequestQuery query)
    {
        var q = _db.SwapRequests.Where(s => s.TenantId == TenantId);
        if (query.Status.HasValue) q = q.Where(s => s.Status == query.Status.Value);

        var total = await q.CountAsync();
        var list = await q.OrderByDescending(s => s.CreateTime)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(s => new
            {
                s.Id, s.ApplicantId, s.ApplicantShiftId, s.ApplicantDate,
                s.TargetId, s.TargetShiftId, s.TargetDate, s.Reason, s.Status, s.CreateTime,
                ApplicantName = _db.Staff.Where(st => st.Id == s.ApplicantId).Select(st => st.Name).FirstOrDefault(),
                TargetName = s.TargetId != null ? _db.Staff.Where(st => st.Id == s.TargetId).Select(st => st.Name).FirstOrDefault() : null,
                ApplicantShiftName = _db.ScheduleShifts.Where(sh => sh.Id == s.ApplicantShiftId).Select(sh => sh.Name).FirstOrDefault(),
                TargetShiftName = s.TargetShiftId != null ? _db.ScheduleShifts.Where(sh => sh.Id == s.TargetShiftId).Select(sh => sh.Name).FirstOrDefault() : null,
            })
            .ToListAsync();
        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> CreateSwapRequest(CreateSwapRequestRequest request)
    {
        var swap = new SwapRequest
        {
            TenantId = TenantId,
            ApplicantId = request.ApplicantId,
            ApplicantShiftId = request.ApplicantShiftId,
            ApplicantDate = request.ApplicantDate,
            TargetId = request.TargetId,
            TargetShiftId = request.TargetShiftId,
            TargetDate = request.TargetDate,
            Reason = request.Reason,
            CreateTime = ChinaTime.Now
        };
        _db.SwapRequests.Add(swap);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(swap, "申请已提交");
    }

    public async Task<ApiResponse> ApproveSwapRequest(long id, ApproveSwapRequest request)
    {
        var swap = await _db.SwapRequests.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == TenantId);
        if (swap == null) return ApiResponse.Error("申请不存在", 404);
        if (swap.Status != 0) return ApiResponse.Error("申请已处理", 400);

        if (request.Status == 1 && swap.TargetId.HasValue && swap.TargetShiftId.HasValue && swap.TargetDate.HasValue)
        {
            // Swap the shifts
            var applicantShift = await _db.StaffShifts.FirstOrDefaultAsync(s =>
                s.TenantId == TenantId && s.StaffId == swap.ApplicantId && s.WorkDate == swap.ApplicantDate);
            var targetShift = await _db.StaffShifts.FirstOrDefaultAsync(s =>
                s.TenantId == TenantId && s.StaffId == swap.TargetId.Value && s.WorkDate == swap.TargetDate.Value);

            if (applicantShift != null)
            {
                applicantShift.ShiftId = swap.TargetShiftId.Value;
                applicantShift.UpdateTime = ChinaTime.Now;
            }
            if (targetShift != null)
            {
                targetShift.ShiftId = swap.ApplicantShiftId;
                targetShift.UpdateTime = ChinaTime.Now;
            }
        }

        swap.Status = request.Status;
        swap.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, request.Status == 1 ? "已批准" : "已拒绝");
    }

    // ===== Dashboard Stats =====

    public async Task<ApiResponse> GetStats()
    {
        var tenantId = TenantId;
        var today = ChinaTime.Now.Date;

        var staffCount = await _db.Staff.CountAsync(s => s.TenantId == tenantId && s.Status == 1);
        var todayShifts = await _db.StaffShifts.CountAsync(s =>
            s.TenantId == tenantId && s.WorkDate == today);
        var todayAppointments = await _db.Reservations.CountAsync(r =>
            r.TenantId == tenantId && r.AppointmentDate == today && r.Status != 0);
        var weekStart = today.AddDays(-(int)today.DayOfWeek);
        var weekEnd = weekStart.AddDays(7);
        var weekWorkDays = await _db.StaffShifts.CountAsync(s =>
            s.TenantId == tenantId && s.WorkDate >= weekStart && s.WorkDate < weekEnd);
        var totalWorkDays = staffCount * 7;
        var attendanceRate = totalWorkDays > 0 ? (int)(weekWorkDays * 100 / totalWorkDays) : 0;

        return ApiResponse.Success(new
        {
            todayStaff = todayShifts,
            todayAppointments,
            todayStaffCount = staffCount,
            attendanceRate
        });
    }
}