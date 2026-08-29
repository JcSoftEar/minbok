using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.Tenant;

[ApiController]
[Route("api/v1/tenant/upload")]
[Authorize]
public class TenantUploadController : ControllerBase
{
    private readonly OssService _ossService;

    public TenantUploadController(OssService ossService)
    {
        _ossService = ossService;
    }

    /// <summary>
    /// Upload a file to the configured OSS and return the public URL
    /// </summary>
    [HttpPost]
    [TenantPermission("banner:create")]
    public async Task<ApiResponse> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return ApiResponse.Error("请选择要上传的文件", 400);

        // Validate file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg", ".bmp" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(ext))
            return ApiResponse.Error("不支持的文件格式，仅支持图片文件(jpg/png/gif/webp/svg/bmp)", 400);

        // Limit file size to 10MB
        if (file.Length > 10 * 1024 * 1024)
            return ApiResponse.Error("文件大小不能超过 10MB", 400);

        var tenantId = GetTenantId();

        using var stream = file.OpenReadStream();
        var (success, url, error) = await _ossService.UploadFileAsync(
            stream, file.FileName, file.ContentType, tenantId);

        if (!success)
            return ApiResponse.Error(error ?? "上传失败", 400);

        return ApiResponse.Success(new { url }, "上传成功");
    }

    private long GetTenantId()
    {
        var claim = User.FindFirst("tenant_id");
        if (claim == null) return 0;
        return long.Parse(claim.Value);
    }
}