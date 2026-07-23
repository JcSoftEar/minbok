using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/admin/activities")]
[Authorize]
[PackagePermission("feature:marketing")]
public class ActivityController : ControllerBase
{
    private readonly ActivityService _service;

    public ActivityController(ActivityService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("marketing:view")]
    public async Task<ApiResponse> GetList([FromQuery] ActivityQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpPost]
    [TenantPermission("marketing:create")]
    public async Task<ApiResponse> Create([FromBody] CreateActivityRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("marketing:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateActivityRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("marketing:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }

    [HttpPut("{id}/toggle")]
    [TenantPermission("marketing:edit")]
    public async Task<ApiResponse> ToggleStatus(long id)
    {
        return await _service.ToggleStatus(id);
    }

    [HttpPost("{id}/service-items")]
    [TenantPermission("marketing:edit")]
    public async Task<ApiResponse> LinkServiceItems(long id, [FromBody] LinkServiceItemsRequest request)
    {
        return await _service.LinkServiceItems(id, request.ServiceItemIds);
    }

    [HttpGet("{id}/service-items")]
    [TenantPermission("marketing:view")]
    public async Task<ApiResponse> GetLinkedServiceItems(long id)
    {
        return await _service.GetLinkedServiceItems(id);
    }
}