using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/tenant/member-levels")]
[Authorize]
[PackagePermission("feature:member")]
public class MemberLevelController : ControllerBase
{
    private readonly MemberLevelService _service;

    public MemberLevelController(MemberLevelService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("member:view")]
    public async Task<ApiResponse> GetList([FromQuery] MemberLevelQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpGet("all")]
    [TenantPermission("member:view")]
    public async Task<ApiResponse> GetAll()
    {
        return await _service.GetAll();
    }

    [HttpPost]
    [TenantPermission("member:create")]
    public async Task<ApiResponse> Create([FromBody] CreateMemberLevelRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("member:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateMemberLevelRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("member:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }
}
