using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class StaffService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public StaffService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(StaffQuery query)
    {
        var tenantId = TenantId;
        var q = _db.Staff.Where(s => s.TenantId == tenantId);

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
        var tenantId = TenantId;
        var list = await _db.Staff
            .Where(s => s.TenantId == tenantId && s.Status == 1)
            .OrderBy(s => s.Name)
            .ToListAsync();
        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> Create(CreateStaffRequest request)
    {
        var tenantId = TenantId;

        // Check tenant config
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 400);

        // 免费版无员工管理功能
        if (!tenant.HasSchedule)
            return ApiResponse.Error("当前套餐不支持员工管理功能", 403);

        // Check staff limit (0 = unlimited)
        if (tenant.StaffLimit > 0)
        {
            var currentCount = await _db.Staff.CountAsync(s => s.TenantId == tenantId);
            if (currentCount >= tenant.StaffLimit)
                return ApiResponse.Error($"员工数量已达上限（{tenant.StaffLimit}个）", 400);
        }

        var staff = new Staff
        {
            TenantId = tenantId,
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
        var tenantId = TenantId;
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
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
        var tenantId = TenantId;
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        if (staff == null)
            return ApiResponse.Error("员工不存在", 404);

        _db.Staff.Remove(staff);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
