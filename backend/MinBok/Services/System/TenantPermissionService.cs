using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Attributes;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.System;

public class TenantPermissionService
{
    private readonly AppDbContext _db;

    public TenantPermissionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetTree()
    {
        var permissions = await _db.TenantPermissions.OrderBy(p => p.Sort).ToListAsync();
        var tree = BuildTree(permissions, 0);
        return ApiResponse.Success(tree);
    }

    public async Task<ApiResponse> GetList(string? module)
    {
        var q = _db.TenantPermissions.AsQueryable();
        if (!string.IsNullOrWhiteSpace(module))
            q = q.Where(p => p.Module == module);
        var list = await q.OrderBy(p => p.Sort).ToListAsync();
        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> Create(CreateTenantPermissionRequest request)
    {
        if (await _db.TenantPermissions.AnyAsync(p => p.Code == request.Code))
            return ApiResponse.Error("权限编码已存在", 400);

        var permission = new TenantPermission
        {
            ParentId = request.ParentId,
            Name = request.Name,
            Code = request.Code,
            Type = request.Type,
            Module = request.Module,
            Action = request.Action,
            Path = request.Path,
            Icon = request.Icon,
            Sort = request.Sort,
            Visible = request.Visible,
            Status = request.Status,
            CreateTime = ChinaTime.Now
        };

        _db.TenantPermissions.Add(permission);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(new { permission.Id }, "创建成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateTenantPermissionRequest request)
    {
        var permission = await _db.TenantPermissions.FindAsync(id);
        if (permission == null)
            return ApiResponse.Error("权限不存在", 404);

        permission.ParentId = request.ParentId;
        permission.Name = request.Name;
        permission.Type = request.Type;
        permission.Module = request.Module;
        permission.Action = request.Action;
        permission.Path = request.Path;
        permission.Icon = request.Icon;
        permission.Sort = request.Sort;
        permission.Visible = request.Visible;
        permission.Status = request.Status;
        permission.UpdateTime = ChinaTime.Now;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "更新成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var permission = await _db.TenantPermissions.FindAsync(id);
        if (permission == null)
            return ApiResponse.Error("权限不存在", 404);

        var hasChildren = await _db.TenantPermissions.AnyAsync(p => p.ParentId == id);
        if (hasChildren)
            return ApiResponse.Error("该权限下有子权限，无法删除", 400);

        var boundCount = await _db.PackagePermissions.CountAsync(pp => pp.PermissionCode == permission.Code);
        if (boundCount > 0)
            return ApiResponse.Error($"该权限已绑定给 {boundCount} 个套餐，无法删除", 400);

        _db.TenantPermissions.Remove(permission);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, "删除成功");
    }

    public async Task<ApiResponse> SyncFromCode()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var controllerTypes = assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(ControllerBase)) || typeof(ControllerBase).IsAssignableFrom(t));

        var discoveredCodes = new HashSet<string>();
        foreach (var type in controllerTypes)
        {
            var classAttrs = type.GetCustomAttributes(typeof(TenantPermissionAttribute), true)
                .Cast<TenantPermissionAttribute>();
            foreach (var attr in classAttrs)
                discoveredCodes.Add(attr.Code);

            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                var methodAttrs = method.GetCustomAttributes(typeof(TenantPermissionAttribute), true)
                    .Cast<TenantPermissionAttribute>();
                foreach (var attr in methodAttrs)
                    discoveredCodes.Add(attr.Code);
            }
        }

        var existingCodes = await _db.TenantPermissions.Select(p => p.Code).ToListAsync();
        var newCodes = discoveredCodes.Except(existingCodes).ToList();

        foreach (var code in newCodes)
        {
            var parts = code.Split(':');
            var module = parts.Length >= 1 ? parts[0] : "other";
            var action = parts.Length >= 2 ? parts[1] : null;
            var isFeature = module == "feature";

            _db.TenantPermissions.Add(new TenantPermission
            {
                Code = code,
                Name = action ?? module,
                Type = isFeature ? (byte)2 : (byte)1,
                Module = module,
                Action = action,
                Sort = 0,
                Visible = isFeature ? (byte)0 : (byte)0,
                Status = 1,
                CreateTime = ChinaTime.Now
            });
        }

        if (newCodes.Count > 0)
            await _db.SaveChangesAsync();

        return ApiResponse.Success(new { total = discoveredCodes.Count, added = newCodes.Count }, $"同步完成：发现 {discoveredCodes.Count} 个，新增 {newCodes.Count} 个");
    }

    public async Task<List<TenantPermission>> GetByCodes(IEnumerable<string> codes)
    {
        var codeList = codes.ToList();
        return await _db.TenantPermissions.Where(p => codeList.Contains(p.Code)).ToListAsync();
    }

    public async Task<List<string>> GetCodesByModules(IEnumerable<string> modules)
    {
        return await _db.TenantPermissions
            .Where(p => modules.Contains(p.Module) && p.Status == 1)
            .Select(p => p.Code)
            .ToListAsync();
    }

    public static List<TenantPermissionTreeItem> BuildTreeWithCheck(List<TenantPermission> permissions, long parentId, HashSet<string> checkedCodes)
    {
        return permissions
            .Where(p => p.ParentId == parentId)
            .OrderBy(p => p.Sort)
            .Select(p => new TenantPermissionTreeItem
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
                IsChecked = checkedCodes.Contains(p.Code),
                Children = BuildTreeWithCheck(permissions, p.Id, checkedCodes)
            })
            .ToList();
    }

    private static List<TenantPermissionTreeItem> BuildTree(List<TenantPermission> permissions, long parentId)
    {
        return permissions
            .Where(p => p.ParentId == parentId)
            .OrderBy(p => p.Sort)
            .Select(p => new TenantPermissionTreeItem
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
                Children = BuildTree(permissions, p.Id)
            })
            .ToList();
    }
}
