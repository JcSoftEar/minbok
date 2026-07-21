using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class CouponService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public CouponService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(CouponQuery query)
    {
        var q = _db.Coupons.Where(c => c.TenantId == TenantId);
        if (!string.IsNullOrEmpty(query.CouponType))
            q = q.Where(c => c.CouponType == query.CouponType);
        if (query.Status.HasValue)
            q = q.Where(c => c.Status == query.Status.Value);

        var total = await q.CountAsync();
        var list = await q.OrderByDescending(c => c.CreateTime)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync();
        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateCouponRequest request)
    {
        var coupon = new Coupon
        {
            TenantId = TenantId,
            Name = request.Name,
            CouponType = request.CouponType,
            Amount = request.Amount,
            Threshold = request.Threshold ?? 0,
            ExpiryType = request.ExpiryType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            ValidDays = request.ValidDays,
            TotalCount = request.TotalCount,
            Scope = request.Scope,
            Description = request.Description,
            CreateTime = ChinaTime.Now
        };
        _db.Coupons.Add(coupon);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(coupon, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateCouponRequest request)
    {
        var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == TenantId);
        if (coupon == null) return ApiResponse.Error("优惠券不存在", 404);

        if (request.Name != null) coupon.Name = request.Name;
        if (request.Amount.HasValue) coupon.Amount = request.Amount.Value;
        if (request.Threshold.HasValue) coupon.Threshold = request.Threshold.Value;
        if (request.StartDate.HasValue) coupon.StartDate = request.StartDate;
        if (request.EndDate.HasValue) coupon.EndDate = request.EndDate;
        if (request.ValidDays.HasValue) coupon.ValidDays = request.ValidDays;
        if (request.TotalCount.HasValue) coupon.TotalCount = request.TotalCount.Value;
        if (request.Scope != null) coupon.Scope = request.Scope;
        if (request.Description != null) coupon.Description = request.Description;
        if (request.Status.HasValue) coupon.Status = request.Status.Value;
        coupon.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> ToggleStatus(long id)
    {
        var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == TenantId);
        if (coupon == null) return ApiResponse.Error("优惠券不存在", 404);
        coupon.Status = coupon.Status == 1 ? (byte)0 : (byte)1;
        coupon.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(new { status = coupon.Status }, coupon.Status == 1 ? "已启用" : "已禁用");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == TenantId);
        if (coupon == null) return ApiResponse.Error("优惠券不存在", 404);
        _db.Coupons.Remove(coupon);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }

    public async Task<ApiResponse> GetStats()
    {
        var tenantId = TenantId;
        var totalSent = await _db.Coupons.Where(c => c.TenantId == tenantId).SumAsync(c => c.ReceivedCount);
        var totalUsed = await _db.Coupons.Where(c => c.TenantId == tenantId).SumAsync(c => c.UsedCount);
        var totalRevenue = totalUsed * 100m; // estimated
        var roi = totalSent > 0 ? Math.Round((double)totalRevenue / totalSent, 1) : 0;

        return ApiResponse.Success(new
        {
            sentCount = totalSent,
            usedCount = totalUsed,
            revenue = totalRevenue,
            roi
        });
    }
}