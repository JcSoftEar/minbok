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

    public async Task<ApiResponse> GetConfig()
    {
        var configs = await _db.Configs
            .Where(c => c.ConfigKey.StartsWith("oss_"))
            .ToListAsync();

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

        foreach (var c in configs)
        {
            if (data.ContainsKey(c.ConfigKey))
            {
                data[c.ConfigKey] = c.ConfigValue ?? "";
            }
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
}