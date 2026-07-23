using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class ServiceItemService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;
    private readonly QuotaHelper _quotaHelper;

    public ServiceItemService(AppDbContext db, TenantContext tenantContext, QuotaHelper quotaHelper)
    {
        _db = db;
        _tenantContext = tenantContext;
        _quotaHelper = quotaHelper;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(ServiceItemQuery query)
    {
        var tenantId = TenantId;
        var q = _db.ServiceItems.Where(i => i.TenantId == tenantId);

        if (query.CategoryId.HasValue)
            q = q.Where(i => i.CategoryId == query.CategoryId.Value);
        if (!string.IsNullOrWhiteSpace(query.Name))
            q = q.Where(i => i.Name.Contains(query.Name));

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(i => i.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateServiceItemRequest request)
    {
        var tenantId = TenantId;

        // Check package quota
        var quotaCheck = await _quotaHelper.CheckQuota("max_services", tenantId);
        if (quotaCheck != null) return quotaCheck;

        // Check package limit
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant != null)
        {
            var package = await _db.Packages.FindAsync(tenant.PackageId);
            if (package != null)
            {
                var currentCount = await _db.ServiceItems.CountAsync(i => i.TenantId == tenantId);
                if (currentCount >= package.MaxServices)
                    return ApiResponse.Error($"服务项目数量已达上限（{package.MaxServices}个）", 400);
            }
        }

        var item = new ServiceItem
        {
            TenantId = tenantId,
            CategoryId = request.CategoryId,
            Name = request.Name,
            Duration = request.Duration,
            Price = request.Price,
            OriginalPrice = request.OriginalPrice,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            Status = 1,
            CreateTime = ChinaTime.Now
        };

        _db.ServiceItems.Add(item);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(item, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateServiceItemRequest request)
    {
        var tenantId = TenantId;
        var item = await _db.ServiceItems.FirstOrDefaultAsync(i => i.Id == id && i.TenantId == tenantId);
        if (item == null)
            return ApiResponse.Error("服务项目不存在", 404);

        if (request.Name != null)
            item.Name = request.Name;
        item.CategoryId = request.CategoryId;
        item.Duration = request.Duration;
        item.Price = request.Price;
        item.OriginalPrice = request.OriginalPrice;
        item.Description = request.Description;
        item.ImageUrl = request.ImageUrl;
        item.Status = request.Status;
        item.UpdateTime = ChinaTime.Now;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var item = await _db.ServiceItems.FirstOrDefaultAsync(i => i.Id == id && i.TenantId == tenantId);
        if (item == null)
            return ApiResponse.Error("服务项目不存在", 404);

        _db.ServiceItems.Remove(item);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
