using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/activities")]
[AllowAnonymous]
public class ClientActivityController : ControllerBase
{
    private readonly ActivityService _activityService;

    public ClientActivityController(ActivityService activityService)
    {
        _activityService = activityService;
    }

    [HttpGet("available")]
    public async Task<ApiResponse> GetAvailable()
    {
        return await _activityService.GetAvailableActivities();
    }
}