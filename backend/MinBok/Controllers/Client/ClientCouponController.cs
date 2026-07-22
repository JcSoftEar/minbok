using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/coupons")]
[Authorize]
public class ClientCouponController : ControllerBase
{
    private readonly CouponService _couponService;

    public ClientCouponController(CouponService couponService)
    {
        _couponService = couponService;
    }

    private long GetCustomerId()
    {
        var claim = User.FindFirst("client_id");
        if (claim == null || !long.TryParse(claim.Value, out var id))
            throw new InvalidOperationException("Client ID not found in token");
        return id;
    }

    [HttpGet("available")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetAvailable()
    {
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
        var customerId = GetCustomerId();
        return await _couponService.ClaimCoupon(id, customerId);
    }

    [HttpGet("mine")]
    public async Task<ApiResponse> GetMine([FromQuery] byte? status)
    {
        var customerId = GetCustomerId();
        return await _couponService.GetMyCoupons(customerId, status);
    }
}