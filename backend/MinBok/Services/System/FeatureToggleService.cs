using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.DTOs;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services.System;

public class FeatureToggleService
{
    private readonly AppDbContext _db;

    public FeatureToggleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetAll()
    {
        var features = await _db.FeatureToggles.OrderBy(f => f.Sort).ToListAsync();
        return ApiResponse.Success(features);
    }

    public async Task<ApiResponse> UpdateStatus(long id, byte status)
    {
        var feature = await _db.FeatureToggles.FindAsync(id);
        if (feature == null)
            return ApiResponse.Error("功能模块不存在", 404);

        feature.Status = status;
        feature.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "更新成功");
    }
}