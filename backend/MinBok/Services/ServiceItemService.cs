using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services;

public class ServiceItemService
{
    private readonly AppDbContext _db;

    public ServiceItemService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetList(ServiceItemQuery query)
    {
        var q = _db.ServiceItems.AsQueryable();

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
        // Check package limit
        var tenantId = await GetTenantId();
        if (tenantId > 0)
        {
            var tenant = await _db.Tenants.FindAsync(tenantId);
            if (tenant != null)
            {
                var package = await _db.Packages.FindAsync(tenant.PackageId);
                if (package != null)
                {
                    var currentCount = await _db.ServiceItems.CountAsync();
                    if (currentCount >= package.MaxServices)
                        return ApiResponse.Error($"服务项目数量已达上限（{package.MaxServices}个）", 400);
                }
            }
        }

        var item = new ServiceItem
        {
            CategoryId = request.CategoryId,
            Name = request.Name,
            Duration = request.Duration,
            Price = request.Price,
            OriginalPrice = request.OriginalPrice,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.ServiceItems.Add(item);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(item, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateServiceItemRequest request)
    {
        var item = await _db.ServiceItems.FindAsync(id);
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
        item.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var item = await _db.ServiceItems.FindAsync(id);
        if (item == null)
            return ApiResponse.Error("服务项目不存在", 404);

        _db.ServiceItems.Remove(item);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }

    private async Task<long> GetTenantId()
    {
        // The TenantContext is populated by TenantMiddleware from JWT
        var tenant = await _db.ServiceItems.FirstOrDefaultAsync() ?? null;
        return 0; // TenantContext will handle filtering via query filter
    }
}
