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

    [HttpGet("revenue-summary")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetRevenueSummary()
    {
        return await _service.GetRevenueSummary();
    }

    [HttpGet("revenue-by-service")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetRevenueByService([FromQuery] ReportQuery query)
    {
        return await _service.GetRevenueByService(query);
    }

    [HttpGet("appointment-stats")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetAppointmentStats()
    {
        return await _service.GetAppointmentStats();
    }

    [HttpGet("appointment-trend")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetAppointmentTrend([FromQuery] ReportQuery query)
    {
        return await _service.GetAppointmentTrend(query);
    }

    [HttpGet("hot-services")]
    [TenantPermission("report:view")]
    public async Task<ApiResponse> GetHotServices([FromQuery] ReportQuery query)
    {
        return await _service.GetHotServices(query);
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