using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;

namespace MinBok.Controllers.System;

[ApiController]
[AllowAnonymous]
public class PublicController : ControllerBase
{
    private readonly AppDbContext _db;

    public PublicController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 获取公开套餐列表（首页展示）
    /// </summary>
    [HttpGet("api/v1/public/packages")]
    public async Task<ApiResponse> GetPackages()
    {
        var packages = await _db.Packages
            .OrderBy(p => p.Level)
            .Select(p => new
            {
                Id = p.Id,
                Level = (int)p.Level,
                Name = p.Name,
                Price = p.Price,
                MaxStaff = p.MaxStaff,
                MaxStores = p.MaxStores,
                MaxServices = p.MaxServices,
                Description = p.Description,
                Features = p.Features,
                PermissionCount = _db.PackagePermissions.Count(pp => pp.PackageId == p.Id)
            })
            .ToListAsync();

        // 补充每个套餐的简要 feature 列表
        var result = packages.Select(p => new
        {
            p.Id,
            p.Level,
            p.Name,
            p.Price,
            p.MaxStaff,
            p.MaxStores,
            p.MaxServices,
            p.Description,
            p.PermissionCount,
            FeatureList = (p.Features ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList()
        });

        return ApiResponse.Success(result);
    }
}