using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/service-categories")]
[Authorize]
public class ServiceCategoryController : ControllerBase
{
    private readonly ServiceCategoryService _service;

    public ServiceCategoryController(ServiceCategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ApiResponse> GetList([FromQuery] ServiceCategoryQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpGet("all")]
    public async Task<ApiResponse> GetAll()
    {
        return await _service.GetAll();
    }

    [HttpPost]
    public async Task<ApiResponse> Create([FromBody] CreateServiceCategoryRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateServiceCategoryRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }
}
