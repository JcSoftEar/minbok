using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/service-categories")]
[Authorize]
[PackagePermission("feature:booking")]
public class ServiceCategoryController : ControllerBase
{
    private readonly ServiceCategoryService _service;

    public ServiceCategoryController(ServiceCategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("category:view")]
    public async Task<ApiResponse> GetList([FromQuery] ServiceCategoryQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpGet("all")]
    [TenantPermission("category:view")]
    public async Task<ApiResponse> GetAll()
    {
        return await _service.GetAll();
    }

    [HttpPost]
    [TenantPermission("category:create")]
    public async Task<ApiResponse> Create([FromBody] CreateServiceCategoryRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("category:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateServiceCategoryRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("category:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }
}
