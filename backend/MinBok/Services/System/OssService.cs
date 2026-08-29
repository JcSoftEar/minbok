using System.Security.Cryptography;
using MinBok.Data;
using MinBok.DTOs;
using Microsoft.EntityFrameworkCore;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;

namespace MinBok.Services.System;

public class OssService
{
    private readonly AppDbContext _db;

    public OssService(AppDbContext db)
    {
        _db = db;
    }

    private async Task<Dictionary<string, string>> GetConfigDict()
    {
        var configs = await _db.Configs
            .Where(c => c.ConfigKey.StartsWith("oss_"))
            .ToListAsync();
        return configs.ToDictionary(c => c.ConfigKey, c => c.ConfigValue ?? "");
    }

    public async Task<ApiResponse> GetConfig()
    {
        var cfg = await GetConfigDict();
        var data = new Dictionary<string, string>
        {
            ["oss_type"] = "",
            ["oss_endpoint"] = "",
            ["oss_bucket"] = "",
            ["oss_access_key_id"] = "",
            ["oss_access_key_secret"] = "",
            ["oss_region"] = "",
            ["oss_public_url"] = ""
        };

        foreach (var (key, value) in cfg)
        {
            if (data.ContainsKey(key))
                data[key] = value;
        }

        return ApiResponse.Success(data);
    }

    public async Task<ApiResponse> SaveConfig(Dictionary<string, string> settings)
    {
        var allowedKeys = new HashSet<string>
        {
            "oss_type", "oss_endpoint", "oss_bucket",
            "oss_access_key_id", "oss_access_key_secret",
            "oss_region", "oss_public_url"
        };

        foreach (var (key, value) in settings)
        {
            if (!allowedKeys.Contains(key)) continue;

            var config = await _db.Configs.FirstOrDefaultAsync(c => c.ConfigKey == key);
            if (config != null)
            {
                config.ConfigValue = value;
                config.UpdateTime = ChinaTime.Now;
            }
            else
            {
                _db.Configs.Add(new Models.Config
                {
                    ConfigKey = key,
                    ConfigValue = value,
                    CreateTime = ChinaTime.Now
                });
            }
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "保存成功");
    }

    public async Task<ApiResponse> TestConnection()
    {
        var configs = await _db.Configs
            .Where(c => c.ConfigKey.StartsWith("oss_"))
            .ToListAsync();

        var cfg = configs.ToDictionary(c => c.ConfigKey, c => c.ConfigValue ?? "");

        var type = cfg.GetValueOrDefault("oss_type", "");
        var endpoint = cfg.GetValueOrDefault("oss_endpoint", "");
        var bucket = cfg.GetValueOrDefault("oss_bucket", "");
        var accessKey = cfg.GetValueOrDefault("oss_access_key_id", "");
        var secretKey = cfg.GetValueOrDefault("oss_access_key_secret", "");

        if (string.IsNullOrWhiteSpace(endpoint))
            return ApiResponse.Error("请先配置 Endpoint", 400);
        if (string.IsNullOrWhiteSpace(bucket))
            return ApiResponse.Error("请先配置 Bucket", 400);
        if (string.IsNullOrWhiteSpace(accessKey) || string.IsNullOrWhiteSpace(secretKey))
            return ApiResponse.Error("请先配置 AccessKey", 400);

        if (type == "minio")
        {
            return await TestMinioConnection(endpoint, bucket, accessKey, secretKey);
        }
        else if (type == "aliyun")
        {
            return await TestAliyunConnection(endpoint, bucket, accessKey, secretKey);
        }
        else
        {
            return ApiResponse.Error("不支持的 OSS 类型，请选择 MinIO 或阿里云 OSS", 400);
        }
    }

    private async Task<ApiResponse> TestMinioConnection(string endpoint, string bucket, string accessKey, string secretKey)
    {
        try
        {
            var client = new MinioClient()
                .WithEndpoint(endpoint)
                .WithCredentials(accessKey, secretKey)
                .WithSSL(false)
                .Build();

            var beArgs = new BucketExistsArgs().WithBucket(bucket);
            bool found = await client.BucketExistsAsync(beArgs);

            if (found)
                return ApiResponse.Success(null, $"MinIO 连接成功，Bucket「{bucket}」已存在");
            else
                return ApiResponse.Success(null, $"MinIO 连接成功，但 Bucket「{bucket}」不存在。请确保该 Bucket 已创建");
        }
        catch (MinioException ex)
        {
            return ApiResponse.Error($"MinIO 连接失败: {ex.Message}", 400);
        }
        catch (Exception ex)
        {
            return ApiResponse.Error($"MinIO 连接失败: {ex.Message}", 400);
        }
    }

    private async Task<ApiResponse> TestAliyunConnection(string endpoint, string bucket, string accessKey, string secretKey)
    {
        try
        {
            var client = new Aliyun.OSS.OssClient(endpoint, accessKey, secretKey);
            var result = await Task.Run(() => client.DoesBucketExist(bucket));

            if (result)
                return ApiResponse.Success(null, $"阿里云 OSS 连接成功，Bucket「{bucket}」已存在");
            else
                return ApiResponse.Success(null, $"阿里云 OSS 连接成功，但 Bucket「{bucket}」不存在");
        }
        catch (Exception ex)
        {
            return ApiResponse.Error($"阿里云 OSS 连接失败: {ex.Message}", 400);
        }
    }

    /// <summary>
    /// Upload a file to the configured OSS and return the public URL
    /// </summary>
    public async Task<(bool Success, string? Url, string? Error)> UploadFileAsync(Stream stream, string fileName, string contentType, long tenantId)
    {
        var cfg = await GetConfigDict();

        var type = cfg.GetValueOrDefault("oss_type", "");
        var endpoint = cfg.GetValueOrDefault("oss_endpoint", "");
        var bucket = cfg.GetValueOrDefault("oss_bucket", "");
        var accessKey = cfg.GetValueOrDefault("oss_access_key_id", "");
        var secretKey = cfg.GetValueOrDefault("oss_access_key_secret", "");
        var publicUrl = cfg.GetValueOrDefault("oss_public_url", "");

        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(bucket) ||
            string.IsNullOrWhiteSpace(accessKey) || string.IsNullOrWhiteSpace(secretKey))
        {
            return (false, null, "OSS 未配置，请先联系管理员配置对象存储");
        }

        // Use content hash as filename for deduplication
        // Copy stream to seekable MemoryStream so we can hash then upload
        var memStream = new MemoryStream();
        await stream.CopyToAsync(memStream);
        memStream.Position = 0;

        var hash = Convert.ToHexString(SHA256.HashData(memStream)).ToLowerInvariant();
        memStream.Position = 0;

        var ext = Path.GetExtension(fileName);
        var objectName = $"banners/{tenantId}/{hash}{ext}";

        if (type == "minio")
        {
            return await UploadToMinio(endpoint, bucket, accessKey, secretKey, publicUrl, memStream, objectName, contentType);
        }
        else if (type == "aliyun")
        {
            return await UploadToAliyun(endpoint, bucket, accessKey, secretKey, memStream, objectName, contentType);
        }
        else
        {
            return (false, null, "不支持的 OSS 类型");
        }
    }

    private async Task<(bool, string? Url, string? Error)> UploadToMinio(
        string endpoint, string bucket, string accessKey, string secretKey,
        string publicUrl, Stream stream, string objectName, string contentType)
    {
        try
        {
            var client = new MinioClient()
                .WithEndpoint(endpoint)
                .WithCredentials(accessKey, secretKey)
                .WithSSL(false)
                .Build();

            var putArgs = new PutObjectArgs()
                .WithBucket(bucket)
                .WithObject(objectName)
                .WithStreamData(stream)
                .WithObjectSize(stream.Length)
                .WithContentType(contentType);

            await client.PutObjectAsync(putArgs);

            var baseUrl = !string.IsNullOrWhiteSpace(publicUrl)
                ? publicUrl.TrimEnd('/')
                : $"http://{endpoint}";
            var url = $"{baseUrl}/{bucket}/{objectName}";

            return (true, url, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"MinIO 上传失败: {ex.Message}");
        }
    }

    private async Task<(bool, string? Url, string? Error)> UploadToAliyun(
        string endpoint, string bucket, string accessKey, string secretKey,
        Stream stream, string objectName, string contentType)
    {
        try
        {
            var client = new Aliyun.OSS.OssClient(endpoint, accessKey, secretKey);

            var result = await Task.Run(() =>
                client.PutObject(bucket, objectName, stream)
            );

            var url = $"https://{bucket}.{endpoint}/{objectName}";
            return (true, url, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"阿里云 OSS 上传失败: {ex.Message}");
        }
    }
}