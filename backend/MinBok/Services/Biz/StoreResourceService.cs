using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class StoreResourceService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public StoreResourceService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(StoreServiceItemQuery query)
    {
        var tenantId = TenantId;
        var q = _db.StoreServiceItems.Where(s => s.TenantId == tenantId);

        if (query.StoreId.HasValue)
            q = q.Where(s => s.StoreId == query.StoreId.Value);
        if (query.ServiceItemId.HasValue)
            q = q.Where(s => s.ServiceItemId == query.ServiceItemId.Value);

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(s => s.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateStoreServiceItemRequest request)
    {
        var tenantId = TenantId;

        // Check duplicate
        var exists = await _db.StoreServiceItems
            .AnyAsync(s => s.StoreId == request.StoreId && s.ServiceItemId == request.ServiceItemId);
        if (exists)
            return ApiResponse.Error("该门店已绑定此服务项目", 400);

        var item = new StoreServiceItem
        {
            TenantId = tenantId,
            StoreId = request.StoreId,
            ServiceItemId = request.ServiceItemId,
            Price = request.Price,
            Duration = request.Duration,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.StoreServiceItems.Add(item);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(item, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateStoreServiceItemRequest request)
    {
        var tenantId = TenantId;
        var item = await _db.StoreServiceItems.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        if (item == null)
            return ApiResponse.Error("门店服务关联不存在", 404);

        item.Price = request.Price;
        item.Duration = request.Duration;
        item.Status = request.Status;
        item.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var item = await _db.StoreServiceItems.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        if (item == null)
            return ApiResponse.Error("门店服务关联不存在", 404);

        _db.StoreServiceItems.Remove(item);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
