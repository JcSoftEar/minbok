using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.Biz;

namespace MinBok.Controllers.Biz;

[ApiController]
[Route("api/v1/tenant/customers")]
[Authorize]
[PackagePermission("feature:customer")]
public class CustomerController : ControllerBase
{
    private readonly CustomerService _service;

    public CustomerController(CustomerService service)
    {
        _service = service;
    }

    [HttpGet]
    [TenantPermission("customer:view")]
    public async Task<ApiResponse> GetList([FromQuery] CustomerQuery query)
    {
        return await _service.GetList(query);
    }

    [HttpPost]
    [TenantPermission("customer:create")]
    public async Task<ApiResponse> Create([FromBody] CreateCustomerRequest request)
    {
        return await _service.Create(request);
    }

    [HttpPut("{id}")]
    [TenantPermission("customer:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateCustomerRequest request)
    {
        return await _service.Update(id, request);
    }

    [HttpDelete("{id}")]
    [TenantPermission("customer:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        return await _service.Delete(id);
    }
}
