using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/store-services")]
[Authorize]
[PackagePermission("feature:store")]
public class StoreResourceController : ControllerBase
{
    private readonly StoreResourceService _service;

    public StoreResourceController(StoreResourceService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("store:view")]
    public async Task<ApiResponse> GetList([FromQuery] StoreServiceItemQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpPost]
    [TenantPermission("store:edit")]
    public async Task<ApiResponse> Create([FromBody] CreateStoreServiceItemRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("store:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateStoreServiceItemRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("store:edit")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }
}
