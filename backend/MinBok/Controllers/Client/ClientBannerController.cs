using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/banners")]
public class ClientBannerController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ClientBannerController(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    public async Task<ApiResponse> GetList([FromQuery] long? storeId)
    {
        var tenantId = _tenantContext.GetRequiredTenantId();

        var q = _db.Banners
            .AsNoTracking()
            .Where(b => b.TenantId == tenantId && b.Status == 1);

        if (storeId.HasValue)
            q = q.Where(b => b.StoreId == null || b.StoreId == storeId.Value);

        var list = await q
            .OrderBy(b => b.Sort)
            .Select(b => new
            {
                b.Title,
                b.Subtitle,
                b.ImageUrl,
                b.Link,
                b.Type
            })
            .ToListAsync();

        return ApiResponse.Success(list);
    }
}