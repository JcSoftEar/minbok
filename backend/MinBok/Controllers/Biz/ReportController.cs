using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/admin/reports")]
[Authorize]
[PackagePermission("feature:report_basic")]
public class ReportController : ControllerBase
{
    private readonly ReportService _service;

    public ReportController(ReportService service)
    {
        _service = service;
    }

    [HttpGet("dashboard")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetDashboard([FromQuery] ReportQuery query)
    {
        return await _service.GetDashboard(query);
    }

    [HttpGet("revenue-summary")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetRevenueSummary()
    {
        return await _service.GetRevenueSummary();
    }

    [HttpGet("appointment-stats")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetAppointmentStats()
    {
        return await _service.GetAppointmentStats();
    }

    [HttpGet("hot-services")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetHotServices([FromQuery] ReportQuery query)
    {
        return await _service.GetHotServices(query);
    }
}