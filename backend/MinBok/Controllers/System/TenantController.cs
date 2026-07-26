using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.Common;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/tenants")]
[SystemAdminOnly]
public class TenantController : ControllerBase
{
    private readonly TenantService _tenantService;

    public TenantController(TenantService tenantService)
    {
        _tenantService = tenantService;
    }

    [HttpGet]
    [Authorize]
    [Permission("system:tenant:query")]
    public async Task<ApiResponse> GetList([FromQuery] TenantQuery query)
    {
        return await _tenantService.GetList(query);
    }

    [HttpPost]
    [Authorize]
    [Permission("system:tenant:add")]
    public async Task<ApiResponse> Create([FromBody] CreateTenantRequest request)
    {
        return await _tenantService.Create(request);
    }

    [HttpPut("{id}")]
    [Authorize]
    [Permission("system:tenant:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateTenantRequest request)
    {
        return await _tenantService.Update(id, request);
    }

    [HttpDelete("{id}")]
    [Authorize]
    [Permission("system:tenant:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _tenantService.Delete(id);
    }
}
