using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/coupons")]
[Authorize]
public class ClientCouponController : ControllerBase
{
    private readonly CouponService _couponService;
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ClientCouponController(CouponService couponService, AppDbContext db, TenantContext tenantContext)
    {
        _couponService = couponService;
        _db = db;
        _tenantContext = tenantContext;
    }

    private async Task<long> GetCustomerId()
    {
        var claim = User.FindFirst("client_id");
        if (claim == null || !long.TryParse(claim.Value, out var id))
            throw new InvalidOperationException("Client ID not found in token");

        // Verify customer exists and belongs to current tenant
        var tenantId = _tenantContext.TenantId;
        if (tenantId == null)
            throw new InvalidOperationException("Tenant context not set");

        var exists = await _db.Customers.AnyAsync(c => c.Id == id && c.TenantId == tenantId.Value);
        if (!exists)
            throw new InvalidOperationException("Customer not found or access denied");

        return id;
    }

    [HttpGet("available")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetAvailable()
    {
        if (!_tenantContext.HasTenant)
            return ApiResponse.Error("缺少租户标识", 400);

        // Anonymous can see available coupons, but claim info depends on login
        var customerId = 0L;
        var clientClaim = User.FindFirst("client_id");
        if (clientClaim != null && long.TryParse(clientClaim.Value, out var cid))
            customerId = cid;

        return await _couponService.GetAvailableCoupons(customerId);
    }

    [HttpPost("{id:long}/claim")]
    public async Task<ApiResponse> Claim(long id)
    {
        var customerId = await GetCustomerId();
        return await _couponService.ClaimCoupon(id, customerId);
    }

    [HttpGet("mine")]
    public async Task<ApiResponse> GetMine([FromQuery] byte? status)
    {
        var customerId = await GetCustomerId();
        return await _couponService.GetMyCoupons(customerId, status);
    }
}