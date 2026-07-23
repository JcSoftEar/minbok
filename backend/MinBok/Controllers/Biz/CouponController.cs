using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/admin/coupons")]
[Authorize]
[PackagePermission("feature:marketing")]
public class CouponController : ControllerBase
{
    private readonly CouponService _service;

    public CouponController(CouponService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("marketing:view")]
    public async Task<ApiResponse> GetList([FromQuery] CouponQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpPost]
    [TenantPermission("marketing:create")]
    public async Task<ApiResponse> Create([FromBody] CreateCouponRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("marketing:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateCouponRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpPut("{id}/toggle")]
    [TenantPermission("marketing:edit")]
    public async Task<ApiResponse> ToggleStatus(long id)
    {
        return await _service.ToggleStatus(id);
    }

    [HttpDelete("{id}")]
    [TenantPermission("marketing:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }

    [HttpGet("stats")]
    [TenantPermission("marketing:view")]
    public async Task<ApiResponse> GetStats()
    {
        return await _service.GetStats();
    }
}