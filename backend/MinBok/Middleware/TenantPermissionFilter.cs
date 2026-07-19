using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MinBok.Attributes;
using MinBok.Data;

namespace MinBok.Middleware;

public class TenantPermissionFilter : IAsyncAuthorizationFilter
{
    private readonly AppDbContext _db;

    public TenantPermissionFilter(AppDbContext db)
    {
        _db = db;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor is not ControllerActionDescriptor actionDescriptor)
            return;

        var methodAttrs = actionDescriptor.MethodInfo
            .GetCustomAttributes(typeof(TenantPermissionAttribute), true)
            .Cast<TenantPermissionAttribute>();

        var classAttrs = actionDescriptor.ControllerTypeInfo
            .GetCustomAttributes(typeof(TenantPermissionAttribute), true)
            .Cast<TenantPermissionAttribute>();

        var requiredCodes = methodAttrs.Concat(classAttrs).Select(a => a.Code).Distinct().ToList();
        if (requiredCodes.Count == 0) return;

        var userType = context.HttpContext.User.FindFirst("user_type")?.Value;
        if (userType != "tenant") return;

        var userIdClaim = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var tenantUserId))
        {
            context.Result = new JsonResult(new { Code = 401, Message = "未认证" }) { StatusCode = 401 };
            return;
        }

        var tenantUser = await _db.TenantUsers.FindAsync(tenantUserId);
        if (tenantUser == null)
        {
            context.Result = new JsonResult(new { Code = 403, Message = "无权限访问" }) { StatusCode = 403 };
            return;
        }

        List<string> userCodes;
        if (!tenantUser.RoleId.HasValue)
        {
            // Tenant admin (RoleId == null) - get permissions from package
            var tenant = await _db.Tenants.FindAsync(tenantUser.TenantId);
            if (tenant == null)
            {
                context.Result = new JsonResult(new { Code = 403, Message = "租户不存在" }) { StatusCode = 403 };
                return;
            }
            var effectivePackageId = tenant.PackageId == 0 ? 1 : tenant.PackageId;
            userCodes = await _db.PackagePermissions
                .Where(pp => pp.PackageId == effectivePackageId)
                .Select(pp => pp.PermissionCode)
                .ToListAsync();
        }
        else
        {
            userCodes = await _db.TenantRolePermissions
                .Where(rp => rp.RoleId == tenantUser.RoleId.Value)
                .Select(rp => rp.PermissionCode)
                .ToListAsync();
        }

        foreach (var code in requiredCodes)
        {
            if (!userCodes.Contains(code))
            {
                context.Result = new JsonResult(new { Code = 403, Message = $"无权限访问（{code}）" }) { StatusCode = 403 };
                return;
            }
        }
    }
}
