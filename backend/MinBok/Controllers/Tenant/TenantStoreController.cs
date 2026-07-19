using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Attributes;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Controllers.Tenant;

[ApiController]
[Route("api/v1/tenant/stores")]
[Authorize]
public class TenantStoreController : ControllerBase
{
    private readonly AppDbContext _db;

    public TenantStoreController(AppDbContext db)
    {
        _db = db;
    }

    private long GetTenantId() =>
        long.Parse(User.FindFirstValue("tenant_id")!);

    [HttpGet]
    [TenantPermission("store:view")]
    public async Task<ApiResponse> GetList([FromQuery] StoreQuery query)
    {
        var tenantId = GetTenantId();
        var q = _db.Stores.Where(s => s.TenantId == tenantId);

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

    [HttpGet("{id}")]
    [TenantPermission("store:view")]
    public async Task<ApiResponse> GetById(long id)
    {
        var tenantId = GetTenantId();
        var store = await _db.Stores.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        if (store == null)
            return ApiResponse.Error("门店不存在", 404);
        return ApiResponse.Success(store);
    }

    [HttpPost]
    [TenantPermission("store:create")]
    public async Task<ApiResponse> Create([FromBody] TenantCreateStoreRequest request)
    {
        var tenantId = GetTenantId();

        // Check tenant store limit
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 400);

        if (tenant.StoreLimit > 0)
        {
            var currentCount = await _db.Stores.CountAsync(s => s.TenantId == tenantId);
            if (currentCount >= tenant.StoreLimit)
                return ApiResponse.Error($"门店数量已达上限（{tenant.StoreLimit}个），请升级套餐或调整上限", 400);
        }

        if (await _db.Stores.AnyAsync(s => s.TenantId == tenantId && s.StoreName == request.StoreName))
            return ApiResponse.Error("门店名称已存在", 400);

        var store = new Store
        {
            TenantId = tenantId,
            StoreName = request.StoreName,
            ContactName = request.ContactName,
            ContactPhone = request.ContactPhone ?? "",
            Address = request.Address,
            BusinessHours = request.BusinessHours,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.Stores.Add(store);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(new { store.Id }, "创建成功");
    }

    [HttpPut("{id}")]
    [TenantPermission("store:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] TenantUpdateStoreRequest request)
    {
        var tenantId = GetTenantId();
        var store = await _db.Stores.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        if (store == null)
            return ApiResponse.Error("门店不存在", 404);

        if (request.StoreName != null && request.StoreName != store.StoreName)
        {
            if (await _db.Stores.AnyAsync(s => s.TenantId == tenantId && s.StoreName == request.StoreName))
                return ApiResponse.Error("门店名称已存在", 400);
            store.StoreName = request.StoreName;
        }
        if (request.ContactName != null)
            store.ContactName = request.ContactName;
        if (request.ContactPhone != null)
            store.ContactPhone = request.ContactPhone;
        if (request.Address != null)
            store.Address = request.Address;
        if (request.BusinessHours != null)
            store.BusinessHours = request.BusinessHours;
        if (request.Status.HasValue)
            store.Status = request.Status.Value;
        store.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "更新成功");
    }

    [HttpDelete("{id}")]
    [TenantPermission("store:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = GetTenantId();
        var store = await _db.Stores.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        if (store == null)
            return ApiResponse.Error("门店不存在", 404);

        _db.Stores.Remove(store);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}

public class TenantCreateStoreRequest
{
    public string StoreName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }
    public string? Address { get; set; }
    public string? BusinessHours { get; set; }
}

public class TenantUpdateStoreRequest
{
    public string? StoreName { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? Address { get; set; }
    public string? BusinessHours { get; set; }
    public byte? Status { get; set; }
}
