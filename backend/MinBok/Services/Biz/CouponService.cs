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

    /// <summary>C端：可领取的优惠券列表</summary>
    public async Task<ApiResponse> GetAvailableCoupons(long customerId)
    {
        var tenantId = TenantId;
        var now = ChinaTime.Now;

        var coupons = await _db.Coupons
            .Where(c => c.TenantId == tenantId && c.Status == 1)
            .ToListAsync();

        // 过滤已过期和已领完的
        var available = coupons.Where(c =>
        {
            if (c.ReceivedCount >= c.TotalCount) return false;
            if (c.ExpiryType == 0 && c.EndDate.HasValue && c.EndDate < now) return false;
            return true;
        }).ToList();

        // 查客户已领数量
        var claimedCounts = await _db.UserCoupons
            .Where(u => u.TenantId == tenantId && u.CustomerId == customerId)
            .GroupBy(u => u.CouponId)
            .Select(g => new { CouponId = g.Key, Count = g.Count() })
            .ToListAsync();

        var claimedMap = claimedCounts.ToDictionary(c => c.CouponId, c => c.Count);

        var result = available.Select(c => new
        {
            c.Id,
            c.Name,
            c.CouponType,
            c.Amount,
            c.Threshold,
            c.ExpiryType,
            c.StartDate,
            c.EndDate,
            c.ValidDays,
            c.Scope,
            c.Description,
            remaining = c.TotalCount - c.ReceivedCount,
            limitPerUser = c.LimitPerUser,
            claimedCount = claimedMap.GetValueOrDefault(c.Id, 0),
            canClaim = claimedMap.GetValueOrDefault(c.Id, 0) < c.LimitPerUser
        });

        return ApiResponse.Success(result);
    }

    /// <summary>C端：领取优惠券</summary>
    public async Task<ApiResponse> ClaimCoupon(long couponId, long customerId)
    {
        var tenantId = TenantId;
        var now = ChinaTime.Now;

        // 预检：加载优惠券基本信息（非跟踪查询，避免与后续事务冲突）
        var coupon = await _db.Coupons.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == couponId && c.TenantId == tenantId);
        if (coupon == null) return ApiResponse.Error("优惠券不存在", 404);
        if (coupon.Status != 1) return ApiResponse.Error("优惠券已停用");
        if (coupon.ExpiryType == 0 && coupon.EndDate.HasValue && coupon.EndDate < now)
            return ApiResponse.Error("优惠券已过期");

        using var tx = await _db.Database.BeginTransactionAsync();

        // 原子性递增：仅在 ReceivedCount < TotalCount 时执行
        var affected = await _db.Coupons
            .Where(c => c.Id == couponId && c.TenantId == tenantId && c.ReceivedCount < c.TotalCount)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.ReceivedCount, c => c.ReceivedCount + 1));

        if (affected == 0)
        {
            await tx.RollbackAsync();
            return ApiResponse.Error("优惠券已领完");
        }

        // 检查每人限领
        var claimedCount = await _db.UserCoupons
            .CountAsync(u => u.TenantId == tenantId && u.CouponId == couponId && u.CustomerId == customerId);

        if (claimedCount >= coupon.LimitPerUser)
        {
            // 回滚已递增的数量
            await _db.Coupons
                .Where(c => c.Id == couponId && c.TenantId == tenantId)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.ReceivedCount, c => c.ReceivedCount - 1));
            await tx.RollbackAsync();
            return ApiResponse.Error("已达到领取上限");
        }

        var userCoupon = new UserCoupon
        {
            TenantId = tenantId,
            CouponId = couponId,
            CustomerId = customerId,
            ClaimTime = now,
            Status = 0
        };
        _db.UserCoupons.Add(userCoupon);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return ApiResponse.Success(new { userCoupon.Id }, "领取成功");
    }

    /// <summary>C端：我的优惠券列表</summary>
    public async Task<ApiResponse> GetMyCoupons(long customerId, byte? status = null)
    {
        var tenantId = TenantId;
        var now = ChinaTime.Now;

        var q = _db.UserCoupons.Where(u => u.TenantId == tenantId && u.CustomerId == customerId);
        if (status.HasValue)
            q = q.Where(u => u.Status == status.Value);

        var list = await q.OrderByDescending(u => u.ClaimTime).ToListAsync();

        var couponIds = list.Select(u => u.CouponId).Distinct().ToList();
        var coupons = await _db.Coupons.Where(c => couponIds.Contains(c.Id)).ToListAsync();
        var couponMap = coupons.ToDictionary(c => c.Id, c => c);

        var result = list.Select(u =>
        {
            var coupon = couponMap.GetValueOrDefault(u.CouponId);
            if (coupon == null) return null;

            // 检查是否过期
            var isExpired = u.Status == 0 && coupon.ExpiryType == 0
                && coupon.EndDate.HasValue && coupon.EndDate < now;
            var realStatus = isExpired ? (byte)2 : u.Status;

            return new
            {
                u.Id,
                u.CouponId,
                coupon.Name,
                coupon.CouponType,
                coupon.Amount,
                coupon.Threshold,
                coupon.Scope,
                coupon.Description,
                u.ClaimTime,
                u.UseTime,
                u.ReservationId,
                status = realStatus,
                expireTime = coupon.ExpiryType == 0 ? coupon.EndDate : u.ClaimTime.AddDays(coupon.ValidDays ?? 0)
            };
        }).Where(r => r != null).ToList();

        return ApiResponse.Success(result);
    }

    /// <summary>使用优惠券（核销）</summary>
    public async Task<ApiResponse> UseCoupon(long userCouponId, long reservationId)
    {
        var tenantId = TenantId;
        var now = ChinaTime.Now;

        var userCoupon = await _db.UserCoupons
            .FirstOrDefaultAsync(u => u.Id == userCouponId && u.TenantId == tenantId);
        if (userCoupon == null) return ApiResponse.Error("优惠券记录不存在", 404);
        if (userCoupon.Status != 0) return ApiResponse.Error("优惠券已使用或已过期");

        var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.Id == userCoupon.CouponId && c.TenantId == tenantId);
        if (coupon == null) return ApiResponse.Error("关联优惠券不存在", 404);

        // 检查有效期
        if (coupon.ExpiryType == 0 && coupon.EndDate.HasValue && coupon.EndDate < now)
        {
            userCoupon.Status = 2; // 标记过期
            await _db.SaveChangesAsync();
            return ApiResponse.Error("优惠券已过期");
        }

        userCoupon.Status = 1;
        userCoupon.UseTime = now;
        userCoupon.ReservationId = reservationId;
        coupon.UsedCount++;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "核销成功");
    }
}