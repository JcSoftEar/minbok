using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.System;

public class TenantUserService
{
    private readonly AppDbContext _db;

    public TenantUserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse> GetPaged(TenantUserQuery query)
    {
        var q = _db.TenantUsers.AsQueryable();

        if (query.TenantId.HasValue)
            q = q.Where(u => u.TenantId == query.TenantId.Value);
        if (!string.IsNullOrWhiteSpace(query.Username))
            q = q.Where(u => u.Username.Contains(query.Username));
        if (!string.IsNullOrWhiteSpace(query.RealName))
            q = q.Where(u => u.RealName.Contains(query.RealName));

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(u => u.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> Create(CreateTenantUserRequest request)
    {
        if (await _db.TenantUsers.AnyAsync(u => u.TenantId == request.TenantId && u.Username == request.Username))
            return ApiResponse.Error("该租户下用户名已存在", 400);

        var user = new TenantUser
        {
            TenantId = request.TenantId,
            Username = request.Username,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            RealName = request.RealName,
            Phone = request.Phone,
            Email = request.Email,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        _db.TenantUsers.Add(user);
        await _db.SaveChangesAsync();

        return ApiResponse.Success(new { user.Id }, "创建成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateTenantUserRequest request)
    {
        var user = await _db.TenantUsers.FindAsync(id);
        if (user == null)
            return ApiResponse.Error("用户不存在", 404);

        user.RealName = request.RealName ?? user.RealName;
        user.Phone = request.Phone ?? user.Phone;
        user.Email = request.Email ?? user.Email;
        user.Status = request.Status;
        user.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "更新成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var user = await _db.TenantUsers.FindAsync(id);
        if (user == null)
            return ApiResponse.Error("用户不存在", 404);

        _db.TenantUsers.Remove(user);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }

    public async Task<ApiResponse> ResetPassword(long id, string? password = null)
    {
        var user = await _db.TenantUsers.FindAsync(id);
        if (user == null)
            return ApiResponse.Error("用户不存在", 404);

        var newPassword = !string.IsNullOrWhiteSpace(password) ? password : "123456";
        user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdateTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Success(null, $"密码已重置为 {newPassword}");
    }
}
