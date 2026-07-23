using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/tenant/members")]
[Authorize]
[PackagePermission("feature:member")]
public class MemberController : ControllerBase
{
    private readonly MemberService _service;

    public MemberController(MemberService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("member:view")]
    public async Task<ApiResponse> GetList([FromQuery] MemberQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpGet("{id}")]
    [TenantPermission("member:view")]
    public async Task<ApiResponse> GetById(long id)
    {
        return await _service.GetById(id);
    }

    [HttpPost]
    [TenantPermission("member:create")]
    public async Task<ApiResponse> Create([FromBody] CreateMemberRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("member:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateMemberRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("member:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }

    [HttpPost("convert-from-customer")]
    [TenantPermission("member:create")]
    public async Task<ApiResponse> ConvertFromCustomer([FromBody] ConvertMemberRequest request)
    {
        return await _service.ConvertFromCustomer(request);
    }

    [HttpPost("{id}/adjust-points")]
    [TenantPermission("member:edit")]
    public async Task<ApiResponse> AdjustPoints(long id, [FromBody] AdjustPointsRequest request)
    {
        return await _service.AdjustPoints(id, request);
    }

    [HttpPost("{id}/adjust-level")]
    [TenantPermission("member:edit")]
    public async Task<ApiResponse> AdjustLevel(long id, [FromBody] AdjustLevelRequest request)
    {
        return await _service.AdjustLevel(id, request);
    }

    [HttpGet("{id}/transactions")]
    [TenantPermission("member:view")]
    public async Task<ApiResponse> GetTransactions(long id, [FromQuery] MemberTransactionQuery query)
    {
        return await _service.GetTransactions(id, query);
    }
}
