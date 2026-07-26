using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/system/tenant-permissions")]
[Authorize]
[SystemAdminOnly]
public class TenantPermissionsController : ControllerBase
{
    private readonly TenantPermissionService _service;

    public TenantPermissionsController(TenantPermissionService service)
    {
        _service = service;
    }

    [HttpGet("tree")]
    [Permission("system:tenant-permission:query")]
    public async Task<ApiResponse> GetTree()
    {
        return await _service.GetTree();
    }

    [HttpGet("list")]
    [Permission("system:tenant-permission:query")]
    public async Task<ApiResponse> GetList([FromQuery] string? module)
    {
        return await _service.GetList(module);
    }

    [HttpPost]
    [Permission("system:tenant-permission:add")]
    public async Task<ApiResponse> Create([FromBody] CreateTenantPermissionRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [Permission("system:tenant-permission:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateTenantPermissionRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [Permission("system:tenant-permission:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }

    [HttpPost("sync")]
    [Permission("system:tenant-permission:sync")]
    public async Task<ApiResponse> SyncFromCode()
    {
        return await _service.SyncFromCode();
    }
}
