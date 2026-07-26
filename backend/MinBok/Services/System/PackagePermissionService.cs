using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.System;

public class PackagePermissionService
{
    private readonly AppDbContext _db;

    public PackagePermissionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<string>> GetAllowedCodes(long packageId)
    {
        return await _db.PackagePermissions
            .Where(pp => pp.PackageId == packageId)
            .Select(pp => pp.PermissionCode)
            .ToListAsync();
    }

    public async Task<ApiResponse> GetBoundCodes(long packageId)
    {
        var codes = await GetAllowedCodes(packageId);
        return ApiResponse.Success(codes);
    }

    public async Task<ApiResponse> GetBoundTree(long packageId)
    {
        // 使用 Type=1（操作级）权限，与 PackagePermission 表中存储的 action 级编码匹配
        var permissions = await _db.TenantPermissions.Where(p => p.Type == 1).OrderBy(p => p.Module).ThenBy(p => p.Sort).ToListAsync();
        var boundCodes = (await GetAllowedCodes(packageId)).ToHashSet();
        // 扁平列表，每个操作权限一行，带 checkbox
        var items = permissions.Select(p => new TenantPermissionTreeItem
        {
            Id = p.Id,
            ParentId = p.ParentId,
            Name = p.Name,
            Code = p.Code,
            Type = p.Type,
            Module = p.Module,
            FeatureCode = p.FeatureCode,
            Action = p.Action,
            Path = p.Path,
            Icon = p.Icon,
            Sort = p.Sort,
            Visible = p.Visible,
            Status = p.Status,
            IsChecked = boundCodes.Contains(p.Code),
            Children = new List<TenantPermissionTreeItem>()
        }).ToList();
        return ApiResponse.Success(items);
    }

    public async Task<ApiResponse> Update(long packageId, UpdatePackagePermissionsRequest request)
    {
        var package = await _db.Packages.FindAsync(packageId);
        if (package == null)
            return ApiResponse.Error("套餐不存在", 404);

        var validCodes = await _db.TenantPermissions.Select(p => p.Code).ToListAsync();
        var invalidCodes = request.PermissionCodes.Except(validCodes).ToList();
        if (invalidCodes.Count > 0)
            return ApiResponse.Error($"以下权限编码不在目录中：{string.Join(", ", invalidCodes)}", 400);

        var existing = await _db.PackagePermissions.Where(pp => pp.PackageId == packageId).ToListAsync();
        _db.PackagePermissions.RemoveRange(existing);

        foreach (var code in request.PermissionCodes.Distinct())
        {
            _db.PackagePermissions.Add(new PackagePermission
            {
                PackageId = packageId,
                PermissionCode = code,
                CreateTime = ChinaTime.Now
            });
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "权限绑定更新成功");
    }

    public async Task<bool> IsAllowed(long packageId, string code)
    {
        return await _db.PackagePermissions.AnyAsync(pp => pp.PackageId == packageId && pp.PermissionCode == code);
    }
}
