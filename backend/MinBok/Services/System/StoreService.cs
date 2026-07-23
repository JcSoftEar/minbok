using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.System;

public class StoreService
{
    private readonly AppDbContext _db;
    private readonly QuotaHelper _quotaHelper;

    public StoreService(AppDbContext db, QuotaHelper quotaHelper)
    {
        _db = db;
        _quotaHelper = quotaHelper;
    }

    public async Task<ApiResponse> GetPaged(StoreQuery query)
    {
        var q = _db.Stores.AsQueryable();

        if (query.TenantId.HasValue)
            q = q.Where(s => s.TenantId == query.TenantId.Value);
        if (!string.IsNullOrWhiteSpace(query.StoreName))
            q = q.Where(s => s.StoreName.Contains(query.StoreName));

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(s => s.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateStoreRequest request)
    {
        // Check package quota
        var quotaCheck = await _quotaHelper.CheckQuota("max_stores", request.TenantId);
        if (quotaCheck != null) return quotaCheck;

        // Check tenant store limit
        var tenant = await _db.Tenants.FindAsync(request.TenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        if (tenant.StoreLimit > 0)
        {
            var currentCount = await _db.Stores.CountAsync(s => s.TenantId == request.TenantId);
            if (currentCount >= tenant.StoreLimit)
                return ApiResponse.Error($"门店数量已达上限（{tenant.StoreLimit}个）", 400);
        }

        if (await _db.Stores.AnyAsync(s => s.TenantId == request.TenantId && s.StoreName == request.StoreName))
            return ApiResponse.Error("该租户下门店名称已存在", 400);

        var store = new Store
        {
            TenantId = request.TenantId,
            StoreName = request.StoreName,
            ContactName = request.ContactName,
            ContactPhone = request.ContactPhone,
            Address = request.Address,
            BusinessHours = request.BusinessHours,
            Status = 1,
            CreateTime = ChinaTime.Now
        };

        _db.Stores.Add(store);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(new { store.Id }, "创建成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateStoreRequest request)
    {
        var store = await _db.Stores.FindAsync(id);
        if (store == null)
            return ApiResponse.Error("门店不存在", 404);

        store.StoreName = request.StoreName ?? store.StoreName;
        store.ContactName = request.ContactName ?? store.ContactName;
        store.ContactPhone = request.ContactPhone ?? store.ContactPhone;
        store.Address = request.Address ?? store.Address;
        store.BusinessHours = request.BusinessHours ?? store.BusinessHours;
        store.Status = request.Status;
        store.UpdateTime = ChinaTime.Now;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "更新成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var store = await _db.Stores.FindAsync(id);
        if (store == null)
            return ApiResponse.Error("门店不存在", 404);

        _db.Stores.Remove(store);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
