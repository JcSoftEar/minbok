using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/features")]
public class FeatureToggleController : ControllerBase
{
    private readonly FeatureToggleService _featureToggleService;

    public FeatureToggleController(FeatureToggleService featureToggleService)
    {
        _featureToggleService = featureToggleService;
    }

    [HttpGet]
    [Authorize]
    [Permission("system:tenant-permission:query")]
    public async Task<ApiResponse> GetAll()
    {
        return await _featureToggleService.GetAll();
    }

    [HttpPut("{id}/status")]
    [Authorize]
    [Permission("system:tenant-permission:edit")]
    public async Task<ApiResponse> UpdateStatus(long id, [FromBody] UpdateStatusRequest request)
    {
        return await _featureToggleService.UpdateStatus(id, request.Status);
    }
}

public class UpdateStatusRequest
{
    public byte Status { get; set; }
}