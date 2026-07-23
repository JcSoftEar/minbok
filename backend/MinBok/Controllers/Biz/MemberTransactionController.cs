using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/tenant/member-transactions")]
[Authorize]
[PackagePermission("feature:member")]
public class MemberTransactionController : ControllerBase
{
    private readonly MemberTransactionService _service;

    public MemberTransactionController(MemberTransactionService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("member:view")]
    public async Task<ApiResponse> GetList([FromQuery] MemberTransactionQuery query)
    {
        return await _service.GetList(query);
    }
}
