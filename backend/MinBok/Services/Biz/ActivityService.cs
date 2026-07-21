using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class ActivityService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ActivityService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(ActivityQuery query)
    {
        var q = _db.MarketingActivities.Where(a => a.TenantId == TenantId);
        if (!string.IsNullOrEmpty(query.Status))
        {
            if (query.Status == "active") q = q.Where(a => a.Status == 1);
            else if (query.Status == "ended") q = q.Where(a => a.Status == 2);
            else if (query.Status == "draft") q = q.Where(a => a.Status == 0);
        }

        var total = await q.CountAsync();
        var list = await q.OrderByDescending(a => a.CreateTime)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateActivityRequest request)
    {
        var activity = new MarketingActivity
        {
            TenantId = TenantId,
            Name = request.Name,
            ActivityType = request.ActivityType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Description = request.Description,
            Rules = request.Rules,
            Status = 0,
            CreateTime = ChinaTime.Now
        };
        _db.MarketingActivities.Add(activity);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(activity, "创建成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateActivityRequest request)
    {
        var activity = await _db.MarketingActivities.FirstOrDefaultAsync(a => a.Id == id && a.TenantId == TenantId);
        if (activity == null) return ApiResponse.Error("活动不存在", 404);

        if (request.Name != null) activity.Name = request.Name;
        if (request.ActivityType != null) activity.ActivityType = request.ActivityType;
        if (request.StartDate.HasValue) activity.StartDate = request.StartDate.Value;
        if (request.EndDate.HasValue) activity.EndDate = request.EndDate.Value;
        if (request.Description != null) activity.Description = request.Description;
        if (request.Rules != null) activity.Rules = request.Rules;
        if (request.Status.HasValue) activity.Status = request.Status.Value;
        activity.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var activity = await _db.MarketingActivities.FirstOrDefaultAsync(a => a.Id == id && a.TenantId == TenantId);
        if (activity == null) return ApiResponse.Error("活动不存在", 404);
        _db.MarketingActivities.Remove(activity);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}