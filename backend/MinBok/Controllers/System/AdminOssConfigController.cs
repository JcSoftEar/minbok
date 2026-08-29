using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/admin/config/oss")]
[Authorize]
[SystemAdminOnly]
public class AdminOssConfigController : ControllerBase
{
    private readonly OssService _ossService;

    public AdminOssConfigController(OssService ossService)
    {
        _ossService = ossService;
    }

    [HttpGet]
    [Permission("system:oss:query")]
    public async Task<ApiResponse> GetConfig()
    {
        return await _ossService.GetConfig();
    }

    [HttpPut]
    [Permission("system:oss:edit")]
    public async Task<ApiResponse> SaveConfig([FromBody] Dictionary<string, string> settings)
    {
        return await _ossService.SaveConfig(settings);
    }

    [HttpPost("test")]
    [Permission("system:oss:edit")]
    public async Task<ApiResponse> TestConnection()
    {
        return await _ossService.TestConnection();
    }
}