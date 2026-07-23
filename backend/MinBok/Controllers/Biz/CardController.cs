using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/tenant/cards")]
[Authorize]
[PackagePermission("feature:marketing")]
public class CardController : ControllerBase
{
    private readonly CardService _service;

    public CardController(CardService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("card:view")]
    public async Task<ApiResponse> GetList([FromQuery] CardQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpGet("{id}")]
    [TenantPermission("card:view")]
    public async Task<ApiResponse> GetById(long id)
    {
        return await _service.GetById(id);
    }

    [HttpPost]
    [TenantPermission("card:create")]
    public async Task<ApiResponse> Create([FromBody] CreateCardRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("card:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateCardRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("card:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }

    [HttpPost("{id}/recharge")]
    [TenantPermission("card:edit")]
    public async Task<ApiResponse> Recharge(long id, [FromBody] RechargeCardRequest request)
    {
        return await _service.Recharge(id, request);
    }

    [HttpPost("{id}/consume")]
    [TenantPermission("card:edit")]
    public async Task<ApiResponse> Consume(long id, [FromBody] ConsumeCardRequest request)
    {
        return await _service.Consume(id, request);
    }

    [HttpPost("{id}/refund")]
    [TenantPermission("card:edit")]
    public async Task<ApiResponse> Refund(long id, [FromBody] RefundCardRequest request)
    {
        return await _service.Refund(id, request);
    }
}
