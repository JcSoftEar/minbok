using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Attributes;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Controllers.Tenant;

[ApiController]
[Route("api/v1/tenant/users")]
[Authorize]
public class TenantUserTenantController : ControllerBase
{
    private readonly AppDbContext _db;

    public TenantUserTenantController(AppDbContext db)
    {
        _db = db;
    }

    private long GetTenantId() =>
        long.Parse(User.FindFirstValue("tenant_id")!);

    [HttpGet]
    [TenantPermission("user:view")]
    public async Task<ApiResponse> GetList([FromQuery] TenantUserQuery query)
    {
        var tenantId = GetTenantId();
        var q = _db.TenantUsers.Where(u => u.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Username))
            q = q.Where(u => u.Username.Contains(query.Username));
        if (!string.IsNullOrWhiteSpace(query.RealName))
            q = q.Where(u => u.RealName.Contains(query.RealName));

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(u => u.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(u => new
            {
                u.Id,
                u.Username,
                u.RealName,
                u.Phone,
                u.Email,
                u.RoleId,
                RoleName = _db.TenantRoles.Where(r => r.Id == u.RoleId).Select(r => r.Name).FirstOrDefault(),
                u.Status,
                u.CreateTime
            })
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    [HttpPost]
    [TenantPermission("user:create")]
    public async Task<ApiResponse> Create([FromBody] CreateTenantUserRequest request)
    {
        var tenantId = GetTenantId();

        var exists = await _db.TenantUsers.AnyAsync(u => u.TenantId == tenantId && u.Username == request.Username);
        if (exists)
            return ApiResponse.Error($"用户名「{request.Username}」已存在", 400);

        var user = new TenantUser
        {
            TenantId = tenantId,
            Username = request.Username,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            RealName = request.RealName,
            Phone = request.Phone,
            Email = request.Email,
            RoleId = request.RoleId,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.TenantUsers.Add(user);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(new { user.Id, user.Username }, "新增成功");
    }

    [HttpPut("{id}")]
    [TenantPermission("user:edit")]
    public async Task<ApiResponse> Update(long id, [FromBody] UpdateTenantUserTenantRequest request)
    {
        var tenantId = GetTenantId();
        var user = await _db.TenantUsers.FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId);
        if (user == null)
            return ApiResponse.Error("用户不存在", 404);
        if (user.RoleId == null)
            return ApiResponse.Error("不能编辑管理员账户", 400);

        if (request.RealName != null)
            user.RealName = request.RealName;
        if (request.Phone != null)
            user.Phone = request.Phone;
        if (request.Email != null)
            user.Email = request.Email;
        if (request.RoleId.HasValue)
            user.RoleId = request.RoleId;
        user.Status = request.Status;
        user.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "编辑成功");
    }

    [HttpPut("{id}/reset-password")]
    [TenantPermission("user:edit")]
    public async Task<ApiResponse> ResetPassword(long id, [FromBody] ResetTenantUserPasswordRequest request)
    {
        var tenantId = GetTenantId();
        var user = await _db.TenantUsers.FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId);
        if (user == null)
            return ApiResponse.Error("用户不存在", 404);
        if (user.RoleId == null)
            return ApiResponse.Error("不能重置管理员密码", 400);

        user.Password = BCrypt.Net.BCrypt.HashPassword(request.Password);
        user.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "密码重置成功");
    }

    [HttpDelete("{id}")]
    [TenantPermission("user:delete")]
    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = GetTenantId();
        var user = await _db.TenantUsers.FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId);
        if (user == null)
            return ApiResponse.Error("用户不存在", 404);
        if (user.RoleId == null)
            return ApiResponse.Error("不能删除管理员账户", 400);

        _db.TenantUsers.Remove(user);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }
}
