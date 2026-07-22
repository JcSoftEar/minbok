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

    public async Task<ApiResponse> ToggleStatus(long id)
    {
        var activity = await _db.MarketingActivities.FirstOrDefaultAsync(a => a.Id == id && a.TenantId == TenantId);
        if (activity == null) return ApiResponse.Error("活动不存在", 404);

        activity.Status = activity.Status switch
        {
            0 => (byte)1,  // draft -> active
            1 => (byte)2,  // active -> ended
            2 => (byte)1,  // ended -> active
            3 => (byte)1,  // cancelled -> active
            _ => (byte)1
        };
        activity.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        var statusText = activity.Status switch
        {
            1 => "已启用",
            2 => "已结束",
            _ => "操作成功"
        };
        return ApiResponse.Success(new { status = activity.Status }, statusText);
    }

    public async Task<ApiResponse> LinkServiceItems(long id, List<long> serviceItemIds)
    {
        var tenantId = TenantId;
        var activity = await _db.MarketingActivities.FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId);
        if (activity == null) return ApiResponse.Error("活动不存在", 404);

        // 验证服务项目存在
        var existingItems = await _db.ServiceItems
            .Where(s => s.TenantId == tenantId && serviceItemIds.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync();
        if (existingItems.Count != serviceItemIds.Count)
            return ApiResponse.Error("部分服务项目不存在", 404);

        // 删除旧关联
        var oldLinks = await _db.ActivityServiceItems
            .Where(a => a.TenantId == tenantId && a.ActivityId == id)
            .ToListAsync();
        _db.ActivityServiceItems.RemoveRange(oldLinks);

        // 添加新关联
        var newLinks = serviceItemIds.Select(siId => new ActivityServiceItem
        {
            TenantId = tenantId,
            ActivityId = id,
            ServiceItemId = siId
        });
        _db.ActivityServiceItems.AddRange(newLinks);

        activity.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "关联服务项目成功");
    }

    public async Task<ApiResponse> GetLinkedServiceItems(long id)
    {
        var tenantId = TenantId;
        var activity = await _db.MarketingActivities.FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId);
        if (activity == null) return ApiResponse.Error("活动不存在", 404);

        var linkedIds = await _db.ActivityServiceItems
            .Where(a => a.TenantId == tenantId && a.ActivityId == id)
            .Select(a => a.ServiceItemId)
            .ToListAsync();

        var items = await _db.ServiceItems
            .Where(s => s.TenantId == tenantId && linkedIds.Contains(s.Id))
            .Select(s => new { s.Id, s.Name, s.Price, s.Duration })
            .ToListAsync();

        return ApiResponse.Success(items);
    }

    /// <summary>C端：当前可用活动列表</summary>
    public async Task<ApiResponse> GetAvailableActivities()
    {
        var tenantId = TenantId;
        var now = ChinaTime.Now;

        var activities = await _db.MarketingActivities
            .Where(a => a.TenantId == tenantId && a.Status == 1
                && a.StartDate <= now && a.EndDate >= now)
            .OrderByDescending(a => a.CreateTime)
            .ToListAsync();

        var result = activities.Select(a => new
        {
            a.Id,
            a.Name,
            a.ActivityType,
            a.StartDate,
            a.EndDate,
            a.Description,
            a.Rules,
            remainingDays = (a.EndDate - now).Days
        });

        return ApiResponse.Success(result);
    }
}