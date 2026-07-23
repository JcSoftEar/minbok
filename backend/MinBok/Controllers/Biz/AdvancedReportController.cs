using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/admin/reports")]
[Authorize]
[PackagePermission("feature:report_advanced")]
public class AdvancedReportController : ControllerBase
{
    private readonly ReportService _service;

    public AdvancedReportController(ReportService service)
    {
        _service = service;
    }

    [HttpGet("revenue-trend")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetRevenueTrend([FromQuery] ReportQuery query)
    {
        return await _service.GetRevenueTrend(query);
    }

    [HttpGet("revenue-by-service")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetRevenueByService([FromQuery] ReportQuery query)
    {
        return await _service.GetRevenueByService(query);
    }

    [HttpGet("appointment-trend")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetAppointmentTrend([FromQuery] ReportQuery query)
    {
        return await _service.GetAppointmentTrend(query);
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

    [HttpGet("customer-ranking")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetCustomerRanking([FromQuery] ReportQuery query)
    {
        return await _service.GetCustomerRanking(query);
    }

    [HttpGet("new-customer-trend")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetNewCustomerTrend([FromQuery] ReportQuery query)
    {
        return await _service.GetNewCustomerTrend(query);
    }
}