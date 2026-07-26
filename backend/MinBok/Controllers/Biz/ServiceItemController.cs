using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/service-items")]
[Authorize]
[PackagePermission("feature:booking")]
public class ServiceItemController : ControllerBase
{
    private readonly ServiceItemService _service;

    public ServiceItemController(ServiceItemService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("service:view")]
    public async Task<ApiResponse> GetList([FromQuery] ServiceItemQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpPost]
    [TenantPermission("service:create")]
    public async Task<ApiResponse> Create([FromBody] CreateServiceItemRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("service:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateServiceItemRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("service:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }
}
