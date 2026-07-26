using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/config")]
public class ConfigController : ControllerBase
{
    private readonly ConfigService _configService;

    public ConfigController(ConfigService configService)
    {
        _configService = configService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse> GetAll()
    {
        return await _configService.GetAll();
    }

    [HttpPut]
    [SystemAdminOnly]
    [Authorize]
    [Permission("system:config:edit")]
    public async Task<ApiResponse> Update([FromBody] Dictionary<string, string> settings)
    {
        return await _configService.Update(settings);
    }
}
