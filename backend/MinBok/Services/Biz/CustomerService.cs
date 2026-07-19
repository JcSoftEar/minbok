using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class CustomerService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public CustomerService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(CustomerQuery query)
    {
        var tenantId = TenantId;
        var q = _db.Customers.Where(c => c.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Name))
            q = q.Where(c => c.Name.Contains(query.Name));
        if (!string.IsNullOrWhiteSpace(query.Phone))
            q = q.Where(c => c.Phone.Contains(query.Phone));

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(c => c.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateCustomerRequest request)
    {
        var tenantId = TenantId;

        var customer = new Customer
        {
            TenantId = tenantId,
            Name = request.Name,
            Phone = request.Phone,
            Remark = request.Remark,
            CreateTime = DateTime.UtcNow
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(customer, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateCustomerRequest request)
    {
        var tenantId = TenantId;
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (customer == null)
            return ApiResponse.Error("客户不存在", 404);

        var nameChanged = request.Name != null && request.Name != customer.Name;
        var phoneChanged = request.Phone != null && request.Phone != customer.Phone;

        if (request.Name != null)
            customer.Name = request.Name;
        if (request.Phone != null)
            customer.Phone = request.Phone;
        if (request.Remark != null)
            customer.Remark = request.Remark;
        customer.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        // Sync to Member if linked
        if (nameChanged || phoneChanged)
        {
            var member = await _db.Members.FirstOrDefaultAsync(m => m.CustomerId == id && m.TenantId == tenantId);
            if (member != null)
            {
                if (request.Name != null) member.Name = request.Name;
                if (request.Phone != null) member.Phone = request.Phone;
                member.UpdateTime = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }

        return ApiResponse.Success(null, "更新成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (customer == null)
            return ApiResponse.Error("客户不存在", 404);

        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
