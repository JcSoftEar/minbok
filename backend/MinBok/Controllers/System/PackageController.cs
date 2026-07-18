using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.Common;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/packages")]
public class PackageController : ControllerBase
{
    private readonly PackageService _packageService;

    public PackageController(PackageService packageService)
    {
        _packageService = packageService;
    }

    [HttpGet]
    [Authorize]
    [PackagePermission(PackageLevel.Free)]
    public async Task<ApiResponse> GetAll()
    {
        return await _packageService.GetAll();
    }

    [HttpPut("{id}")]
    [Authorize]
    [Permission("system:package:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] Dictionary<string, JsonElement> updates)
    {
        return await _packageService.Update(id, updates);
    }
}
