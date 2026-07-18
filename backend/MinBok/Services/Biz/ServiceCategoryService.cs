using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class ServiceCategoryService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ServiceCategoryService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(ServiceCategoryQuery query)
    {
        var tenantId = TenantId;
        var q = _db.ServiceCategories.Where(c => c.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Name))
            q = q.Where(c => c.Name.Contains(query.Name));

        var total = await q.CountAsync();
        var list = await q
            .OrderBy(c => c.Sort)
            .ThenByDescending(c => c.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> GetAll()
    {
        var tenantId = TenantId;
        var list = await _db.ServiceCategories
            .Where(c => c.TenantId == tenantId && c.Status == 1)
            .OrderBy(c => c.Sort)
            .ToListAsync();
        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> Create(CreateServiceCategoryRequest request)
    {
        var category = new ServiceCategory
        {
            TenantId = TenantId,
            Name = request.Name,
            Sort = request.Sort,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.ServiceCategories.Add(category);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(category, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateServiceCategoryRequest request)
    {
        var tenantId = TenantId;
        var category = await _db.ServiceCategories.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (category == null)
            return ApiResponse.Error("服务分类不存在", 404);

        if (request.Name != null)
            category.Name = request.Name;
        category.Sort = request.Sort;
        category.Status = request.Status;
        category.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var category = await _db.ServiceCategories.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (category == null)
            return ApiResponse.Error("服务分类不存在", 404);

        // Check if any service items use this category
        if (await _db.ServiceItems.AnyAsync(si => si.CategoryId == id && si.TenantId == tenantId))
            return ApiResponse.Error("该分类下存在服务项目，无法删除", 400);

        _db.ServiceCategories.Remove(category);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
