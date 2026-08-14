using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/tenant/reservations")]
[Authorize]
[PackagePermission("feature:booking")]
public class ReservationController : ControllerBase
{
    private readonly ReservationService _service;

    public ReservationController(ReservationService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("reservation:view")]
    public async Task<ApiResponse> GetList([FromQuery] ReservationQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpPost]
    [TenantPermission("reservation:create")]
    public async Task<ApiResponse> Create([FromBody] CreateReservationRequest request)
    {
        return await _service.Create(request);
    }

    /// <summary>确认预约（分配员工和时间）</summary>
    [HttpPut("{id}/confirm")]
    [TenantPermission("reservation:edit")]
    public async Task<ApiResponse> Confirm(long id, [FromBody] ConfirmReservationRequest request)
    {
        return await _service.Confirm(id, request);
    }

    /// <summary>标记已上门</summary>
    [HttpPut("{id}/arrive")]
    [TenantPermission("reservation:edit")]
    public async Task<ApiResponse> MarkArrived(long id)
    {
        return await _service.MarkArrived(id);
    }

    /// <summary>完成服务</summary>
    [HttpPut("{id}/complete")]
    [TenantPermission("reservation:edit")]
    public async Task<ApiResponse> Complete(long id)
    {
        return await _service.Complete(id);
    }

    /// <summary>取消预约</summary>
    [HttpPut("{id}/cancel")]
    [TenantPermission("reservation:edit")]
    public async Task<ApiResponse> Cancel(long id, [FromBody] CancelReservationRequest request)
    {
        return await _service.Cancel(id, request);
    }

    /// <summary>延期预约</summary>
    [HttpPut("{id}/postpone")]
    [TenantPermission("reservation:edit")]
    public async Task<ApiResponse> Postpone(long id, [FromBody] PostponeReservationRequest request)
    {
        return await _service.Postpone(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("reservation:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }
}
