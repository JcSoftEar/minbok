using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Client;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/staff")]
public class ClientStaffController : ControllerBase
{
    private readonly ClientBizService _bizService;

    public ClientStaffController(ClientBizService bizService)
    {
        _bizService = bizService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse> GetStaff([FromQuery] long? storeId)
    {
        return await _bizService.GetStaff(storeId);
    }

    [HttpGet("schedules")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetSchedules([FromQuery] long? staffId, [FromQuery] DateTime? date)
    {
        return await _bizService.GetSchedules(staffId, date);
    }
}
