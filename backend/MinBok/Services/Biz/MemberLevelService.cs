using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class MemberLevelService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public MemberLevelService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(MemberLevelQuery query)
    {
        var tenantId = TenantId;
        var q = _db.MemberLevels.Where(l => l.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Name))
            q = q.Where(l => l.Name.Contains(query.Name));
        if (query.Status.HasValue)
            q = q.Where(l => l.Status == query.Status.Value);

        var total = await q.CountAsync();
        var list = await q.OrderBy(l => l.Sort).ToListAsync();
        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> GetAll()
    {
        var tenantId = TenantId;
        var list = await _db.MemberLevels
            .Where(l => l.TenantId == tenantId && l.Status == 1)
            .OrderBy(l => l.Sort)
            .ToListAsync();
        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> Create(CreateMemberLevelRequest request)
    {
        var tenantId = TenantId;
        var level = new MemberLevel
        {
            TenantId = tenantId,
            Name = request.Name,
            Sort = request.Sort,
            MinPoints = request.MinPoints,
            Discount = request.Discount,
            GiftPoints = request.GiftPoints,
            Remark = request.Remark,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };
        _db.MemberLevels.Add(level);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(level, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateMemberLevelRequest request)
    {
        var tenantId = TenantId;
        var level = await _db.MemberLevels.FirstOrDefaultAsync(l => l.Id == id && l.TenantId == tenantId);
        if (level == null) return ApiResponse.Error("等级不存在", 404);

        if (request.Name != null) level.Name = request.Name;
        if (request.Sort.HasValue) level.Sort = request.Sort.Value;
        if (request.MinPoints.HasValue) level.MinPoints = request.MinPoints.Value;
        if (request.Discount.HasValue) level.Discount = request.Discount.Value;
        if (request.GiftPoints.HasValue) level.GiftPoints = request.GiftPoints.Value;
        if (request.Remark != null) level.Remark = request.Remark;
        if (request.Status.HasValue) level.Status = request.Status.Value;
        level.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "更新成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var level = await _db.MemberLevels.FirstOrDefaultAsync(l => l.Id == id && l.TenantId == tenantId);
        if (level == null) return ApiResponse.Error("等级不存在", 404);

        _db.MemberLevels.Remove(level);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
