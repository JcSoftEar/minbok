using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;

namespace MinBok.Controllers.Public;

[ApiController]
[Route("api/v1/public")]
public class PublicController : ControllerBase
{
    private readonly AppDbContext _db;

    public PublicController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("packages")]
    [AllowAnonymous]
    public async Task<ApiResponse> GetPackages()
    {
        var packages = await _db.Packages
            .OrderBy(p => p.Level)
            .Select(p => new PublicPackageResponse
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Period = "年",
                Features = p.Features != null
                    ? p.Features.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList()
                    : new List<string>(),
                StaffLimit = p.MaxStaff,
                StoreLimit = p.MaxStores,
                Recommended = p.Level == PackageLevel.Standard
            })
            .ToListAsync();

        return ApiResponse.Success(packages);
    }
}