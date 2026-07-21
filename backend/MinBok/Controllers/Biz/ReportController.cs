using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/admin/reports")]
[Authorize]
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

    [HttpGet("revenue-trend")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetRevenueTrend([FromQuery] ReportQuery query)
    {
        return await _service.GetRevenueTrend(query);
    }

    [HttpGet("appointment-distribution")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetAppointmentDistribution([FromQuery] ReportQuery query)
    {
        return await _service.GetAppointmentDistribution(query);
    }

    [HttpGet("service-distribution")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetServiceDistribution([FromQuery] ReportQuery query)
    {
        return await _service.GetServiceDistribution(query);
    }

    [HttpGet("employee-ranking")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetEmployeeRanking([FromQuery] ReportQuery query)
    {
        return await _service.GetEmployeeRanking(query);
    }
}