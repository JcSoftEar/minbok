using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Client;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/tenant")]
public class ClientTenantController : ControllerBase
{
    private readonly ClientBizService _bizService;

    public ClientTenantController(ClientBizService bizService)
    {
        _bizService = bizService;
    }

    [HttpGet("info")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetInfo()
    {
        return await _bizService.GetTenantInfo();
    }
}
