using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Client;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/reservations")]
[Authorize]
public class ClientReservationController : ControllerBase
{
    private readonly ClientReservationService _service;

    public ClientReservationController(ClientReservationService service)
    {
        _service = service;
    }

    [HttpGet("mine")]
    public async Task<ApiResponse> GetMine([FromQuery] byte? status)
    {
        return await _service.GetMyReservations(User, status);
    }

    [HttpGet("{id:long}")]
    public async Task<ApiResponse> GetDetail(long id)
    {
        return await _service.GetDetail(User, id);
    }

    [HttpPost]
    public async Task<ApiResponse> Create([FromBody] CreateReservationRequest request)
    {
        return await _service.Create(User, request);
    }

    [HttpPut("{id:long}/cancel")]
    public async Task<ApiResponse> Cancel(long id, [FromBody] CancelReservationRequest request)
    {
        return await _service.Cancel(User, id, request);
    }

    [HttpPut("{id:long}/reschedule")]
    public async Task<ApiResponse> Reschedule(long id, [FromBody] ClientRescheduleRequest request)
    {
        return await _service.Reschedule(User, id, request);
    }
}
