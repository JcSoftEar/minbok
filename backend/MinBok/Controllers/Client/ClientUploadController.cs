using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/upload")]
[Authorize]
public class ClientUploadController : ControllerBase
{
    private readonly OssService _ossService;

    public ClientUploadController(OssService ossService)
    {
        _ossService = ossService;
    }

    [HttpPost]
    public async Task<ApiResponse> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return ApiResponse.Error("请选择要上传的文件", 400);

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(ext))
            return ApiResponse.Error("不支持的文件格式，仅支持图片文件(jpg/png/gif/webp)", 400);

        if (file.Length > 5 * 1024 * 1024)
            return ApiResponse.Error("文件大小不能超过 5MB", 400);

        var clientId = GetClientId();
        using var stream = file.OpenReadStream();
        var (success, url, error) = await _ossService.UploadFileAsync(
            stream, file.FileName, file.ContentType, clientId);

        if (!success)
            return ApiResponse.Error(error ?? "上传失败", 400);

        return ApiResponse.Success(new { url }, "上传成功");
    }

    private long GetClientId()
    {
        var claim = User.FindFirst("client_id");
        if (claim == null || !long.TryParse(claim.Value, out var id))
            throw new InvalidOperationException("Client ID not found in token");
        return id;
    }
}