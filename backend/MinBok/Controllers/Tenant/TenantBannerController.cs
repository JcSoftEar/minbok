using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Attributes;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Controllers.Tenant;

[ApiController]
[Route("api/v1/tenant/banners")]
[Authorize]
public class TenantBannerController : ControllerBase
{
    private readonly AppDbContext _db;

    public TenantBannerController(AppDbContext db)
    {
        _db = db;
    }

    private long GetTenantId() =>
        long.Parse(User.FindFirstValue("tenant_id")!);

    [HttpGet]
    [TenantPermission("banner:view")]
    public async Task<ApiResponse> GetList([FromQuery] BannerQuery query)
    {
        var tenantId = GetTenantId();
        var q = _db.Banners.Where(b => b.TenantId == tenantId);

        if (query.StoreId.HasValue)
            q = q.Where(b => b.StoreId == null || b.StoreId == query.StoreId.Value);

        if (!string.IsNullOrWhiteSpace(query.Title))
            q = q.Where(b => b.Title.Contains(query.Title));

        var total = await q.CountAsync();
        var list = await q
            .OrderBy(b => b.Sort)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    [HttpGet("{id}")]
    [TenantPermission("banner:view")]
    public async Task<ApiResponse> GetById(long id)
    {
        var tenantId = GetTenantId();
        var banner = await _db.Banners.FirstOrDefaultAsync(b => b.Id == id && b.TenantId == tenantId);
        if (banner == null)
            return ApiResponse.Error("轮播图不存在", 404);
        return ApiResponse.Success(banner);
    }

    [HttpPost]
    [TenantPermission("banner:create")]
    public async Task<ApiResponse> Create([FromBody] CreateBannerRequest request)
    {
        var tenantId = GetTenantId();

        var banner = new Banner
        {
            TenantId = tenantId,
            StoreId = request.StoreId,
            Title = request.Title,
            Subtitle = request.Subtitle,
            ImageUrl = request.ImageUrl,
            Link = request.Link,
            Type = request.Type,
            Sort = request.Sort,
            Status = 1,
            CreateTime = ChinaTime.Now
        };

        _db.Banners.Add(banner);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(new { banner.Id }, "创建成功");
    }

    [HttpPut("{id}")]
    [TenantPermission("banner:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateBannerRequest request)
    {
        var tenantId = GetTenantId();
        var banner = await _db.Banners.FirstOrDefaultAsync(b => b.Id == id && b.TenantId == tenantId);
        if (banner == null)
            return ApiResponse.Error("轮播图不存在", 404);

        if (request.Title != null)
            banner.Title = request.Title;
        if (request.Subtitle != null)
            banner.Subtitle = request.Subtitle;
        if (request.ImageUrl != null)
            banner.ImageUrl = request.ImageUrl;
        if (request.Link != null)
            banner.Link = request.Link;
        if (request.Type.HasValue)
            banner.Type = request.Type.Value;
        if (request.Sort.HasValue)
            banner.Sort = request.Sort.Value;
        if (request.StoreId.HasValue)
            banner.StoreId = request.StoreId.Value == 0 ? null : request.StoreId.Value;
        if (request.Status.HasValue)
            banner.Status = request.Status.Value;
        banner.UpdateTime = ChinaTime.Now;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "更新成功");
    }

    [HttpDelete("{id}")]
    [TenantPermission("banner:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = GetTenantId();
        var banner = await _db.Banners.FirstOrDefaultAsync(b => b.Id == id && b.TenantId == tenantId);
        if (banner == null)
            return ApiResponse.Error("轮播图不存在", 404);

        _db.Banners.Remove(banner);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}

public class BannerQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public long? StoreId { get; set; }
    public string? Title { get; set; }
}

public class CreateBannerRequest
{
    public long? StoreId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ImageUrl { get; set; }
    public string? Link { get; set; }
    public byte Type { get; set; } = 0;
    public int Sort { get; set; } = 0;
}

public class UpdateBannerRequest
{
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? ImageUrl { get; set; }
    public string? Link { get; set; }
    public byte? Type { get; set; }
    public int? Sort { get; set; }
    public long? StoreId { get; set; }
    public byte? Status { get; set; }
}