using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services;

public class TenantService
{
    private readonly AppDbContext _db;

    public TenantService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetList(TenantQuery query)
    {
        var q = _db.Tenants.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Name))
            q = q.Where(t => t.TenantName.Contains(query.Name));
        if (!string.IsNullOrWhiteSpace(query.ContactName))
            q = q.Where(t => t.ContactName.Contains(query.ContactName));

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(t => t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateTenantRequest request)
    {
        var tenant = new Tenant
        {
            TenantName = request.TenantName,
            ContactName = request.ContactName,
            ContactPhone = request.ContactPhone,
            IndustryType = request.IndustryType,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.Tenants.Add(tenant);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(tenant, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateTenantRequest request)
    {
        var tenant = await _db.Tenants.FindAsync(id);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        tenant.TenantName = request.TenantName ?? tenant.TenantName;
        tenant.ContactName = request.ContactName ?? tenant.ContactName;
        tenant.ContactPhone = request.ContactPhone ?? tenant.ContactPhone;
        tenant.Status = request.Status;
        if (request.PackageId.HasValue)
            tenant.PackageId = request.PackageId.Value;
        if (request.PackageExpireTime.HasValue)
            tenant.PackageExpireTime = request.PackageExpireTime;
        tenant.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenant = await _db.Tenants.FindAsync(id);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        _db.Tenants.Remove(tenant);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
