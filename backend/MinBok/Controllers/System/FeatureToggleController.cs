using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/features")]
[SystemAdminOnly]
public class FeatureToggleController : ControllerBase
{
    private readonly FeatureToggleService _featureToggleService;

    public FeatureToggleController(FeatureToggleService featureToggleService)
    {
        _featureToggleService = featureToggleService;
    }

    [HttpGet]
    [Authorize]
    [Permission("system:feature:query")]
    public async Task<ApiResponse> GetAll()
    {
        return await _featureToggleService.GetAll();
    }

    [HttpGet("{id}")]
    [Authorize]
    [Permission("system:feature:query")]
    public async Task<ApiResponse> GetById(long id)
    {
        return await _featureToggleService.GetById(id);
    }

    [HttpPost]
    [Authorize]
    [Permission("system:feature:add")]
    public async Task<ApiResponse> Create([FromBody] CreateFeatureRequest request)
    {
        return await _featureToggleService.Create(request);
    }

    [HttpPut("{id}")]
    [Authorize]
    [Permission("system:feature:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateFeatureRequest request)
    {
        return await _featureToggleService.Update(id, request);
    }

    [HttpDelete("{id}")]
    [Authorize]
    [Permission("system:feature:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _featureToggleService.Delete(id);
    }

    [HttpPut("{id}/status")]
    [Authorize]
    [Permission("system:feature:edit")]
    public async Task<ApiResponse> UpdateStatus(long id, [FromBody] UpdateStatusRequest request)
    {
        return await _featureToggleService.UpdateStatus(id, request.Status);
    }
}

public class UpdateStatusRequest
{
    public byte Status { get; set; }
}
