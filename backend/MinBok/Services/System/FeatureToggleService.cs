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

    public async Task<ApiResponse> GetById(long id)
    {
        var feature = await _db.FeatureToggles.FindAsync(id);
        if (feature == null)
            return ApiResponse.Error("功能模块不存在", 404);

        return ApiResponse.Success(feature);
    }

    public async Task<ApiResponse> Create(CreateFeatureRequest request)
    {
        if (await _db.FeatureToggles.AnyAsync(f => f.Code == request.Code))
            return ApiResponse.Error("功能编码已存在", 400);

        var feature = new FeatureToggle
        {
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            Icon = request.Icon,
            Sort = request.Sort,
            Status = request.Status,
            CreateTime = ChinaTime.Now
        };

        _db.FeatureToggles.Add(feature);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(new { feature.Id }, "创建成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateFeatureRequest request)
    {
        var feature = await _db.FeatureToggles.FindAsync(id);
        if (feature == null)
            return ApiResponse.Error("功能模块不存在", 404);

        feature.Name = request.Name;
        feature.Description = request.Description;
        feature.Icon = request.Icon;
        feature.Sort = request.Sort;
        feature.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "更新成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var feature = await _db.FeatureToggles.FindAsync(id);
        if (feature == null)
            return ApiResponse.Error("功能模块不存在", 404);

        _db.FeatureToggles.Remove(feature);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "删除成功");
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