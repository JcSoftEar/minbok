using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Tenant;

namespace MinBok.Controllers.Tenant;

[ApiController]
[Route("api/v1/tenant/roles")]
[Authorize]
public class TenantRoleController : ControllerBase
{
    private readonly TenantRoleService _service;

    public TenantRoleController(TenantRoleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ApiResponse> GetList([FromQuery] TenantRoleQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpGet("all")]
    public async Task<ApiResponse> GetAll()
    {
        return await _service.GetAll();
    }

    [HttpPost]
    public async Task<ApiResponse> Create([FromBody] CreateTenantRoleRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateTenantRoleRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }

    [HttpGet("{id}/permissions")]
    public async Task<ApiResponse> GetPermissions(long id)
    {
        return await _service.GetPermissions(id);
    }

    [HttpPut("{id}/permissions")]
    public async Task<ApiResponse> SetPermissions(long id, [FromBody] TenantRolePermissionRequest request)
    {
        return await _service.SetPermissions(id, request);
    }
}
