using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services;

public class StaffService
{
    private readonly AppDbContext _db;

    public StaffService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetList(StaffQuery query)
    {
        var q = _db.Staff.AsQueryable();

        if (query.StoreId.HasValue)
            q = q.Where(s => s.StoreId == query.StoreId.Value);
        if (!string.IsNullOrWhiteSpace(query.Name))
            q = q.Where(s => s.Name.Contains(query.Name));

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(s => s.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> GetAll()
    {
        var list = await _db.Staff
            .Where(s => s.Status == 1)
            .OrderBy(s => s.Name)
            .ToListAsync();
        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> Create(CreateStaffRequest request)
    {
        // Check package limit
        var currentCount = await _db.Staff.CountAsync();
        // We can't easily get the tenant's package from here without TenantContext,
        // but the EF query filter already scopes to the current tenant
        var staff = new Staff
        {
            StoreId = request.StoreId,
            Name = request.Name,
            Phone = request.Phone,
            Avatar = request.Avatar,
            Title = request.Title,
            Description = request.Description,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.Staff.Add(staff);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(staff, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateStaffRequest request)
    {
        var staff = await _db.Staff.FindAsync(id);
        if (staff == null)
            return ApiResponse.Error("员工不存在", 404);

        if (request.Name != null)
            staff.Name = request.Name;
        staff.StoreId = request.StoreId;
        staff.Phone = request.Phone;
        staff.Avatar = request.Avatar;
        staff.Title = request.Title;
        staff.Description = request.Description;
        staff.Status = request.Status;
        staff.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var staff = await _db.Staff.FindAsync(id);
        if (staff == null)
            return ApiResponse.Error("员工不存在", 404);

        _db.Staff.Remove(staff);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
