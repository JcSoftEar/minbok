using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Common;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/activities")]
[AllowAnonymous]
public class ClientActivityController : ControllerBase
{
    private readonly ActivityService _activityService;
    private readonly TenantContext _tenantContext;

    public ClientActivityController(ActivityService activityService, TenantContext tenantContext)
    {
        _activityService = activityService;
        _tenantContext = tenantContext;
    }

    [HttpGet("available")]
    public async Task<ApiResponse> GetAvailable()
    {
        if (!_tenantContext.HasTenant)
            return ApiResponse.Error("缺少租户标识", 400);
        return await _activityService.GetAvailableActivities();
    }
}