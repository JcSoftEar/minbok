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

    public async Task<ApiResponse> Update(long id, Dictionary<string, JsonElement> updates)
    {
        var pkg = await _db.Packages.FindAsync(id);
        if (pkg == null)
            return ApiResponse.Error("套餐不存在", 404);

        if (updates.TryGetValue("price", out var price) && price.ValueKind == JsonValueKind.Number)
            pkg.Price = price.GetDecimal();
        if (updates.TryGetValue("maxStaff", out var staff) && staff.ValueKind == JsonValueKind.Number)
            pkg.MaxStaff = staff.GetInt32();
        if (updates.TryGetValue("maxStores", out var stores) && stores.ValueKind == JsonValueKind.Number)
            pkg.MaxStores = stores.GetInt32();
        if (updates.TryGetValue("maxServices", out var services) && services.ValueKind == JsonValueKind.Number)
            pkg.MaxServices = services.GetInt32();
        if (updates.TryGetValue("features", out var features) && features.ValueKind == JsonValueKind.String)
            pkg.Features = features.GetString();
        if (updates.TryGetValue("description", out var desc) && desc.ValueKind == JsonValueKind.String)
            pkg.Description = desc.GetString();

        pkg.UpdateTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "保存成功");
    }
}
