using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class ScheduleService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ScheduleService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(ScheduleQuery query)
    {
        var tenantId = TenantId;
        var q = _db.StaffSchedules.Where(s => s.TenantId == tenantId);

        if (query.StoreId.HasValue)
            q = q.Where(s => s.StoreId == query.StoreId.Value);
        if (query.StaffId.HasValue)
            q = q.Where(s => s.StaffId == query.StaffId.Value);

        var total = await q.CountAsync();
        var list = await q
            .OrderBy(s => s.DateType)
            .ThenBy(s => s.DayOfWeek)
            .ThenBy(s => s.SpecificDate)
            .ThenBy(s => s.StartTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(s => new
            {
                s.Id,
                s.StoreId,
                s.StaffId,
                s.DateType,
                s.DayOfWeek,
                s.SpecificDate,
                s.StartTime,
                s.EndTime,
                s.Status,
                s.CreateTime,
                StaffName = _db.Staff.Where(st => st.Id == s.StaffId).Select(st => st.Name).FirstOrDefault(),
                StoreName = _db.Stores.Where(st => st.Id == s.StoreId).Select(st => st.StoreName).FirstOrDefault()
            })
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateScheduleRequest request)
    {
        var tenantId = TenantId;

        // Check tenant config
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 400);

        // 免费版无排班管理功能
        if (!tenant.HasSchedule)
            return ApiResponse.Error("当前套餐不支持排班管理功能", 403);

        // Validate time format
        if (!IsValidTime(request.StartTime) || !IsValidTime(request.EndTime))
            return ApiResponse.Error("时间格式错误，请使用 HH:mm 格式", 400);

        if (string.Compare(request.StartTime, request.EndTime) >= 0)
            return ApiResponse.Error("开始时间必须早于结束时间", 400);

        // Check duplicate
        var exists = await _db.StaffSchedules.AnyAsync(s =>
            s.TenantId == tenantId &&
            s.StaffId == request.StaffId &&
            s.DateType == request.DateType &&
            ((request.DateType == 0 && s.DayOfWeek == request.DayOfWeek) ||
             (request.DateType == 1 && s.SpecificDate == request.SpecificDate)) &&
            s.StartTime == request.StartTime &&
            s.EndTime == request.EndTime);

        if (exists)
            return ApiResponse.Error("该排班已存在", 400);

        var schedule = new StaffSchedule
        {
            TenantId = tenantId,
            StoreId = request.StoreId,
            StaffId = request.StaffId,
            DateType = request.DateType,
            DayOfWeek = request.DateType == 0 ? request.DayOfWeek : null,
            SpecificDate = request.DateType == 1 ? request.SpecificDate : null,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.StaffSchedules.Add(schedule);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(schedule, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateScheduleRequest request)
    {
        var tenantId = TenantId;
        var schedule = await _db.StaffSchedules.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        if (schedule == null)
            return ApiResponse.Error("排班不存在", 404);

        if (request.StartTime != null)
        {
            if (!IsValidTime(request.StartTime))
                return ApiResponse.Error("时间格式错误，请使用 HH:mm 格式", 400);
            schedule.StartTime = request.StartTime;
        }
        if (request.EndTime != null)
        {
            if (!IsValidTime(request.EndTime))
                return ApiResponse.Error("时间格式错误，请使用 HH:mm 格式", 400);
            schedule.EndTime = request.EndTime;
        }
        schedule.Status = request.Status;
        schedule.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var schedule = await _db.StaffSchedules.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        if (schedule == null)
            return ApiResponse.Error("排班不存在", 404);

        _db.StaffSchedules.Remove(schedule);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }

    private static bool IsValidTime(string time)
    {
        return TimeOnly.TryParse(time, out _);
    }
}
