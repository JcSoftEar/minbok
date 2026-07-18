using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Client;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/stores")]
public class ClientStoreController : ControllerBase
{
    private readonly ClientBizService _bizService;

    public ClientStoreController(ClientBizService bizService)
    {
        _bizService = bizService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse> GetList()
    {
        return await _bizService.GetStores();
    }

    [HttpGet("{id:long}")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetDetail(long id)
    {
        return await _bizService.GetStoreDetail(id);
    }
}
