using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/stores")]
[Authorize]
[SystemAdminOnly]
public class StoreController : ControllerBase
{
    private readonly StoreService _storeService;

    public StoreController(StoreService storeService)
    {
        _storeService = storeService;
    }

    [HttpGet]
    [Permission("system:store:query")]
    public async Task<ApiResponse> GetPaged([FromQuery] StoreQuery query)
    {
        return await _storeService.GetPaged(query);
    }

    [HttpPost]
    [Permission("system:store:add")]
    public async Task<ApiResponse> Create([FromBody] CreateStoreRequest request)
    {
        return await _storeService.Create(request);
    }

    [HttpPut("{id}")]
    [Permission("system:store:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateStoreRequest request)
    {
        return await _storeService.Update(id, request);
    }

    [HttpDelete("{id}")]
    [Permission("system:store:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _storeService.Delete(id);
    }
}
