using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services;

public class TenantRoleService
{
    private readonly AppDbContext _db;

    public TenantRoleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetList(TenantRoleQuery query)
    {
        var q = _db.TenantRoles.AsQueryable();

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
        var list = await _db.TenantRoles
            .Where(r => r.Status == 1)
            .ToListAsync();
        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> Create(CreateTenantRoleRequest request)
    {
        var role = new TenantRole
        {
            Name = request.Name,
            Description = request.Description,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.TenantRoles.Add(role);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(role, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateTenantRoleRequest request)
    {
        var role = await _db.TenantRoles.FindAsync(id);
        if (role == null)
            return ApiResponse.Error("角色不存在", 404);

        if (request.Name != null)
            role.Name = request.Name;
        role.Description = request.Description ?? role.Description;
        role.Status = request.Status;
        role.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var role = await _db.TenantRoles.FindAsync(id);
        if (role == null)
            return ApiResponse.Error("角色不存在", 404);

        // Check if any users are using this role
        var userCount = await _db.TenantUsers.CountAsync(u => u.RoleId == id);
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
        var codes = await _db.TenantRolePermissions
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.PermissionCode)
            .ToListAsync();

        return ApiResponse.Success(codes);
    }

    public async Task<ApiResponse> SetPermissions(long roleId, TenantRolePermissionRequest request)
    {
        var role = await _db.TenantRoles.FindAsync(roleId);
        if (role == null)
            return ApiResponse.Error("角色不存在", 404);

        // Remove existing permissions
        var existing = await _db.TenantRolePermissions
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync();
        _db.TenantRolePermissions.RemoveRange(existing);

        // Add new permissions
        foreach (var code in request.PermissionCodes)
        {
            _db.TenantRolePermissions.Add(new TenantRolePermission
            {
                RoleId = roleId,
                PermissionCode = code
            });
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "权限设置成功");
    }

    public async Task<List<string>> GetUserPermissions(long tenantUserId)
    {
        var tenantUser = await _db.TenantUsers.FindAsync(tenantUserId);
        if (tenantUser == null || !tenantUser.RoleId.HasValue)
            return new List<string>();

        var permissions = await _db.TenantRolePermissions
            .Where(rp => rp.RoleId == tenantUser.RoleId.Value)
            .Select(rp => rp.PermissionCode)
            .ToListAsync();

        return permissions;
    }
}
