using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.System;

public class PackageService
{
    private readonly AppDbContext _db;

    public PackageService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetAll()
    {
        var packages = await _db.Packages.OrderBy(p => p.Level).ToListAsync();
        return ApiResponse.Success(packages);
    }

    public async Task<ApiResponse> Update(long id, PackageUpdateDto update)
    {
        var pkg = await _db.Packages.FindAsync(id);
        if (pkg == null)
            return ApiResponse.Error("套餐不存在", 404);

        // Validate feature codes
        List<string>? validCodes = null;
        if (!string.IsNullOrEmpty(update.Features))
        {
            var codes = update.Features
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct()
                .ToList();

            var validFeatureCodes = await _db.FeatureToggles
                .Where(f => f.Status == 1)
                .Select(f => f.Code)
                .ToListAsync();

            validCodes = codes.Where(c => validFeatureCodes.Contains(c)).ToList();
            
            if (validCodes.Count != codes.Count)
            {
                return ApiResponse.Error("包含无效或已禁用的功能编码", 400);
            }
        }

        using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            pkg.Price = update.Price;
            pkg.MaxStaff = update.MaxStaff;
            pkg.MaxStores = update.MaxStores;
            pkg.MaxServices = update.MaxServices;
            pkg.MaxAdminUsers = update.MaxAdminUsers;
            pkg.MaxDailyReservations = update.MaxDailyReservations;
            pkg.DataRetentionDays = update.DataRetentionDays;
            pkg.Features = update.Features;
            pkg.Description = update.Description;
            pkg.UpdateTime = ChinaTime.Now;

            // Sync biz_package_feature: delete old, insert new
            var oldFeatures = await _db.PackageFeatures.Where(pf => pf.PackageId == id).ToListAsync();
            _db.PackageFeatures.RemoveRange(oldFeatures);

            if (validCodes != null && validCodes.Count > 0)
            {
                var newFeatures = validCodes.Select(c => new PackageFeature
                {
                    PackageId = id,
                    FeatureCode = c,
                    CreateTime = ChinaTime.Now
                }).ToList();

                _db.PackageFeatures.AddRange(newFeatures);
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return ApiResponse.Success(null, "保存成功");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
