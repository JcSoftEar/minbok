using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/system/package-permissions")]
[Authorize]
[SystemAdminOnly]
public class PackagePermissionsController : ControllerBase
{
    private readonly PackagePermissionService _service;

    public PackagePermissionsController(PackagePermissionService service)
    {
        _service = service;
    }

    [HttpGet]
    [Permission("system:package:permission")]
    public async Task<ApiResponse> GetBoundTree([FromQuery] long packageId)
    {
        return await _service.GetBoundTree(packageId);
    }

    [HttpPut("{packageId}")]
    [Permission("system:package:edit")]
    public async Task<ApiResponse> Update(long packageId, [FromBody] UpdatePackagePermissionsRequest request)
    {
        return await _service.Update(packageId, request);
    }
}
