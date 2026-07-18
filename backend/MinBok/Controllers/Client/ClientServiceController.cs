using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Client;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/services")]
public class ClientServiceController : ControllerBase
{
    private readonly ClientBizService _bizService;

    public ClientServiceController(ClientBizService bizService)
    {
        _bizService = bizService;
    }

    [HttpGet("categories")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetCategories()
    {
        return await _bizService.GetCategories();
    }

    [HttpGet("items")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetItems([FromQuery] long? categoryId, [FromQuery] long? storeId)
    {
        return await _bizService.GetServiceItems(categoryId, storeId);
    }
}
