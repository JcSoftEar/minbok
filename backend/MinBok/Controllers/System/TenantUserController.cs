using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/tenant-users")]
[Authorize]
[SystemAdminOnly]
public class TenantUserController : ControllerBase
{
    private readonly TenantUserService _tenantUserService;

    public TenantUserController(TenantUserService tenantUserService)
    {
        _tenantUserService = tenantUserService;
    }

    [HttpGet]
    [Permission("system:tenant-user:query")]
    public async Task<ApiResponse> GetPaged([FromQuery] TenantUserQuery query)
    {
        return await _tenantUserService.GetPaged(query);
    }

    [HttpPost]
    [Permission("system:tenant-user:add")]
    public async Task<ApiResponse> Create([FromBody] CreateTenantUserRequest request)
    {
        return await _tenantUserService.Create(request);
    }

    [HttpPut("{id}")]
    [Permission("system:tenant-user:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateTenantUserRequest request)
    {
        return await _tenantUserService.Update(id, request);
    }

    [HttpDelete("{id}")]
    [Permission("system:tenant-user:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _tenantUserService.Delete(id);
    }

    [HttpPut("{id}/reset-password")]
    [Permission("system:tenant-user:edit")]
    public async Task<ApiResponse> ResetPassword(long id, [FromBody] ResetTenantUserPasswordRequest? request)
    {
        return await _tenantUserService.ResetPassword(id, request?.Password);
    }
}
