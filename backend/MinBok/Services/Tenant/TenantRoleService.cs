using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;
using MinBok.Services.System;

namespace MinBok.Services.Tenant;

public class TenantRoleService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;
    private readonly PackagePermissionService _packagePermissionService;
    private readonly TenantPermService _tenantPermService;

    public TenantRoleService(AppDbContext db, TenantContext tenantContext, PackagePermissionService packagePermissionService, TenantPermService tenantPermService)
    {
        _db = db;
        _tenantContext = tenantContext;
        _packagePermissionService = packagePermissionService;
        _tenantPermService = tenantPermService;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(TenantRoleQuery query)
    {
        var tenantId = TenantId;
        var q = _db.TenantRoles.Where(r => r.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Name))
            q = q.Where(r => r.Name.Contains(query.Name));

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(r => r.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> GetAll()
    {
        var tenantId = TenantId;
        var list = await _db.TenantRoles
            .Where(r => r.TenantId == tenantId && r.Status == 1)
            .ToListAsync();
        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> Create(CreateTenantRoleRequest request)
    {
        var role = new TenantRole
        {
            TenantId = TenantId,
            Name = request.Name,
            Description = request.Description,
            Status = 1,
            CreateTime = ChinaTime.Now
        };

        _db.TenantRoles.Add(role);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(role, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateTenantRoleRequest request)
    {
        var tenantId = TenantId;
        var role = await _db.TenantRoles.FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId);
        if (role == null)
            return ApiResponse.Error("角色不存在", 404);

        if (role.IsSystem)
            return ApiResponse.Error("系统角色不允许编辑", 400);

        if (request.Name != null)
            role.Name = request.Name;
        role.Description = request.Description ?? role.Description;
        role.Status = request.Status;
        role.UpdateTime = ChinaTime.Now;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var role = await _db.TenantRoles.FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId);
        if (role == null)
            return ApiResponse.Error("角色不存在", 404);

        if (role.IsSystem)
            return ApiResponse.Error("系统角色不允许删除", 400);

        // Check if any users are using this role
        var userCount = await _db.TenantUsers.CountAsync(u => u.TenantId == tenantId && u.RoleId == id);
        if (userCount > 0)
            return ApiResponse.Error($"该角色下有 {userCount} 个用户，无法删除", 400);

        _db.TenantRolePermissions.RemoveRange(
            await _db.TenantRolePermissions.Where(rp => rp.RoleId == id).ToListAsync());

        _db.TenantRoles.Remove(role);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }

    public async Task<ApiResponse> GetPermissions(long roleId)
    {
        var tenantId = TenantId;
        var role = await _db.TenantRoles.FirstOrDefaultAsync(r => r.Id == roleId && r.TenantId == tenantId);
        if (role == null)
            return ApiResponse.Error("角色不存在", 404);

        var codes = await _db.TenantRolePermissions
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.PermissionCode)
            .ToListAsync();

        return ApiResponse.Success(codes);
    }

    public async Task<ApiResponse> SetPermissions(long roleId, TenantRolePermissionRequest request)
    {
        var tenantId = TenantId;
        var role = await _db.TenantRoles.FirstOrDefaultAsync(r => r.Id == roleId && r.TenantId == tenantId);
        if (role == null)
            return ApiResponse.Error("角色不存在", 404);

        if (role.IsSystem)
            return ApiResponse.Error("系统角色权限由套餐自动管理，不允许手动修改", 400);

        // Filter codes to those allowed by the tenant's package
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 400);

        var allowedCodes = await _packagePermissionService.GetAllowedCodes(tenant.PackageId);
        var validCodes = request.PermissionCodes
            .Where(c => allowedCodes.Contains(c))
            .Distinct()
            .ToList();

        // Remove existing permissions
        var existing = await _db.TenantRolePermissions
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync();
        _db.TenantRolePermissions.RemoveRange(existing);

        // Add new permissions
        foreach (var code in validCodes)
        {
            _db.TenantRolePermissions.Add(new TenantRolePermission
            {
                RoleId = roleId,
                PermissionCode = code
            });
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Success(new { total = validCodes.Count, skipped = request.PermissionCodes.Count - validCodes.Count }, "权限设置成功");
    }

    /// <summary>
    /// 返回该租户可分配的权限树（受套餐约束）+ 当前角色已勾选的项
    /// </summary>
    public async Task<ApiResponse> GetAssignablePermissions(long roleId)
    {
        var tenantId = TenantId;
        var role = await _db.TenantRoles.FirstOrDefaultAsync(r => r.Id == roleId && r.TenantId == tenantId);
        if (role == null)
            return ApiResponse.Error("角色不存在", 404);

        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 400);

        var allowedCodes = await _packagePermissionService.GetAllowedCodes(tenant.PackageId);
        var checkedCodes = await _db.TenantRolePermissions
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.PermissionCode)
            .ToListAsync();

        // 包含套餐允许的权限 + 这些权限的父级（保持树形结构）
        var allowedSet = allowedCodes.ToHashSet();
        var tree = await _db.TenantPermissions
            .Where(p => allowedSet.Contains(p.Code) || _db.TenantPermissions.Any(c => c.ParentId == p.Id && allowedSet.Contains(c.Code)))
            .OrderBy(p => p.Sort)
            .ToListAsync();

        var nodeList = tree.Select(p => new
        {
            p.Id,
            p.ParentId,
            p.Code,
            p.Name,
            p.Type,
            p.Module,
            p.Action,
            p.Path,
            p.Icon,
            p.Sort,
            p.Visible,
            IsChecked = checkedCodes.Contains(p.Code)
        }).ToList();

        return ApiResponse.Success(nodeList);
    }

    public async Task<List<string>> GetUserPermissions(long tenantUserId)
    {
        var tenantUser = await _db.TenantUsers.FindAsync(tenantUserId);
        if (tenantUser == null) return new List<string>();

        if (!tenantUser.RoleId.HasValue)
        {
            // Tenant admin (RoleId == null) - return permissions from tenant_perm (independent of package)
            return await _tenantPermService.GetByTenantId(tenantUser.TenantId);
        }

        return await _db.TenantRolePermissions
            .Where(rp => rp.RoleId == tenantUser.RoleId.Value)
            .Select(rp => rp.PermissionCode)
            .ToListAsync();
    }
}
