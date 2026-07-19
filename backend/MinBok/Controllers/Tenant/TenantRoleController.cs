using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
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
    [TenantPermission("role:view")]
    public async Task<ApiResponse> GetList([FromQuery] TenantRoleQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpGet("all")]
    [TenantPermission("role:view")]
    public async Task<ApiResponse> GetAll()
    {
        return await _service.GetAll();
    }

    [HttpPost]
    [TenantPermission("role:create")]
    public async Task<ApiResponse> Create([FromBody] CreateTenantRoleRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("role:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateTenantRoleRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("role:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }

    [HttpGet("{id}/permissions")]
    [TenantPermission("role:view")]
    public async Task<ApiResponse> GetPermissions(long id)
    {
        return await _service.GetPermissions(id);
    }

    [HttpGet("{id}/assignable-permissions")]
    [TenantPermission("role:view")]
    public async Task<ApiResponse> GetAssignablePermissions(long id)
    {
        return await _service.GetAssignablePermissions(id);
    }

    [HttpPut("{id}/permissions")]
    [TenantPermission("role:edit")]
    public async Task<ApiResponse> SetPermissions(long id, [FromBody] TenantRolePermissionRequest request)
    {
        return await _service.SetPermissions(id, request);
    }
}
