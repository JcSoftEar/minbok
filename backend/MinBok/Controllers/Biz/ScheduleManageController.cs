using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/admin/schedule")]
[Authorize]
[PackagePermission("feature:scheduling")]
public class ScheduleManageController : ControllerBase
{
    private readonly ScheduleManageService _service;

    public ScheduleManageController(ScheduleManageService service)
    {
        _service = service;
    }

    // ===== Shift CRUD =====

    [HttpGet("shifts")]
    [TenantPermission("schedule:view")]
    public async Task<ApiResponse> GetShifts([FromQuery] ScheduleShiftQuery query)
    {
        return await _service.GetShifts(query);
    }

    [HttpGet("shifts/all")]
    [TenantPermission("schedule:view")]
    public async Task<ApiResponse> GetAllShifts()
    {
        return await _service.GetAllShifts();
    }

    [HttpPost("shifts")]
    [TenantPermission("schedule:create")]
    public async Task<ApiResponse> CreateShift([FromBody] CreateScheduleShiftRequest request)
    {
        return await _service.CreateShift(request);
    }

    [HttpPut("shifts/{id}")]
    [TenantPermission("schedule:edit")]
    public async Task<ApiResponse> UpdateShift(long id, [FromBody] UpdateScheduleShiftRequest request)
    {
        return await _service.UpdateShift(id, request);
    }

    [HttpDelete("shifts/{id}")]
    [TenantPermission("schedule:delete")]
    public async Task<ApiResponse> DeleteShift(long id)
    {
        return await _service.DeleteShift(id);
    }

    // ===== Staff Shift =====

    [HttpGet("staff-shifts")]
    [TenantPermission("schedule:view")]
    public async Task<ApiResponse> GetStaffShifts([FromQuery] StaffShiftQuery query)
    {
        return await _service.GetStaffShifts(query);
    }

    [HttpGet("week")]
    [TenantPermission("schedule:view")]
    public async Task<ApiResponse> GetWeekShifts([FromQuery] DateTime weekStart)
    {
        return await _service.GetWeekShifts(weekStart);
    }

    [HttpPost("staff-shifts")]
    [TenantPermission("schedule:create")]
    public async Task<ApiResponse> CreateStaffShift([FromBody] CreateStaffShiftRequest request)
    {
        return await _service.CreateStaffShift(request);
    }

    [HttpPut("staff-shifts/{id}")]
    [TenantPermission("schedule:edit")]
    public async Task<ApiResponse> UpdateStaffShift(long id, [FromBody] UpdateStaffShiftRequest request)
    {
        return await _service.UpdateStaffShift(id, request);
    }

    [HttpDelete("staff-shifts/{id}")]
    [TenantPermission("schedule:delete")]
    public async Task<ApiResponse> DeleteStaffShift(long id)
    {
        return await _service.DeleteStaffShift(id);
    }

    [HttpPost("batch")]
    [TenantPermission("schedule:create")]
    public async Task<ApiResponse> BatchCreateShifts([FromBody] BatchCreateStaffShiftRequest request)
    {
        return await _service.BatchCreateShifts(request);
    }

    // ===== Swap Request =====

    [HttpGet("swap-requests")]
    [TenantPermission("schedule:view")]
    public async Task<ApiResponse> GetSwapRequests([FromQuery] SwapRequestQuery query)
    {
        return await _service.GetSwapRequests(query);
    }

    [HttpPost("swap-requests")]
    [TenantPermission("schedule:create")]
    public async Task<ApiResponse> CreateSwapRequest([FromBody] CreateSwapRequestRequest request)
    {
        return await _service.CreateSwapRequest(request);
    }

    [HttpPut("swap-requests/{id}/approve")]
    [TenantPermission("schedule:edit")]
    public async Task<ApiResponse> ApproveSwapRequest(long id, [FromBody] ApproveSwapRequest request)
    {
        return await _service.ApproveSwapRequest(id, request);
    }

    // ===== Stats =====

    [HttpGet("stats")]
    [TenantPermission("schedule:view")]
    public async Task<ApiResponse> GetStats()
    {
        return await _service.GetStats();
    }
}