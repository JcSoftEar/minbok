using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/tenant/schedules")]
[Authorize]
public class ScheduleController : ControllerBase
{
    private readonly ScheduleService _service;

    public ScheduleController(ScheduleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ApiResponse> GetList([FromQuery] ScheduleQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpPost]
    public async Task<ApiResponse> Create([FromBody] CreateScheduleRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateScheduleRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }
}
