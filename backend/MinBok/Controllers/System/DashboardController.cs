using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/platform/dashboard")]
[SystemAdminOnly]
public class DashboardController : ControllerBase
{
    private readonly PlatformDashboardService _service;

    public DashboardController(PlatformDashboardService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize]
    public async Task<ApiResponse> GetDashboard()
    {
        return await _service.GetDashboard();
    }
}