using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.System;

public class ConfigService
{
    private readonly AppDbContext _db;

    public ConfigService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetAll()
    {
        var configs = await _db.Configs.OrderBy(c => c.Id).ToListAsync();

        var data = new Dictionary<string, object>();
        foreach (var c in configs)
        {
            data[c.ConfigKey] = c.ConfigValue ?? "";
        }

        return ApiResponse.Success(data);
    }

    public async Task<ApiResponse> Update(Dictionary<string, string> settings)
    {
        foreach (var (key, value) in settings)
        {
            // 预约端默认域名校验：需包含 http:// 或 https:// 前缀
            if (key == "default_booking_domain" && !string.IsNullOrWhiteSpace(value))
            {
                var v = value.Trim().TrimEnd('/');
                if (!v.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                    !v.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    return ApiResponse.Error("默认预约端域名需以 http:// 或 https:// 开头", 400);
                }
            }

            var config = await _db.Configs.FirstOrDefaultAsync(c => c.ConfigKey == key);
            if (config != null)
            {
                config.ConfigValue = value;
                config.UpdateTime = ChinaTime.Now;
            }
            else
            {
                _db.Configs.Add(new Config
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

    public async Task<string?> GetConfigValue(string key)
    {
        var config = await _db.Configs.FirstOrDefaultAsync(c => c.ConfigKey == key);
        return config?.ConfigValue;
    }
}
