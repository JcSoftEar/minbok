using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/tenants/{id}/permissions")]
[Authorize]
[SystemAdminOnly]
public class TenantPermController : ControllerBase
{
    private readonly TenantPermService _tenantPermService;

    public TenantPermController(TenantPermService tenantPermService)
    {
        _tenantPermService = tenantPermService;
    }

    [HttpGet]
    [Permission("system:tenant:edit")]
    public async Task<ApiResponse> GetPermissions(long id)
    {
        var codes = await _tenantPermService.GetByTenantId(id);
        return ApiResponse.Success(codes);
    }

    [HttpPut]
    [Permission("system:tenant:edit")]
    public async Task<ApiResponse> SetPermissions(long id, [FromBody] TenantPermRequest request)
    {
        try
        {
            await _tenantPermService.SetPermissions(id, request.PermissionCodes);
            return ApiResponse.Success(null, "权限设置成功");
        }
        catch (InvalidOperationException ex)
        {
            return ApiResponse.Error(ex.Message, 400);
        }
    }
}
