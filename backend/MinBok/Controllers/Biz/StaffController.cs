using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/staff")]
[Authorize]
public class StaffController : ControllerBase
{
    private readonly StaffService _service;

    public StaffController(StaffService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ApiResponse> GetList([FromQuery] StaffQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpGet("all")]
    public async Task<ApiResponse> GetAll()
    {
        return await _service.GetAll();
    }

    [HttpPost]
    public async Task<ApiResponse> Create([FromBody] CreateStaffRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateStaffRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }
}
