using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MinBok.Attributes;
using MinBok.Common;
using MinBok.Data;

namespace MinBok.Middleware;

public class PackagePermissionFilter : IAsyncAuthorizationFilter
{
    private readonly TenantContext _tenantContext;
    private readonly AppDbContext _db;

    public PackagePermissionFilter(TenantContext tenantContext, AppDbContext db)
    {
        _tenantContext = tenantContext;
        _db = db;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor is not ControllerActionDescriptor actionDescriptor)
            return;

        var attr = actionDescriptor.MethodInfo
            .GetCustomAttributes(typeof(PackagePermissionAttribute), true)
            .Cast<PackagePermissionAttribute>()
            .FirstOrDefault()
            ?? actionDescriptor.ControllerTypeInfo
                .GetCustomAttributes(typeof(PackagePermissionAttribute), true)
                .Cast<PackagePermissionAttribute>()
                .FirstOrDefault();

        if (attr == null) return;

        if (!_tenantContext.HasTenant) return;

        var tenantId = _tenantContext.GetRequiredTenantId();
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null) return;

        var hasPermission = await _db.PackagePermissions
            .AnyAsync(pp => pp.PackageId == tenant.PackageId && pp.PermissionCode == attr.Code);

        if (!hasPermission)
        {
            context.Result = new JsonResult(new
            {
                Code = 403,
                Message = $"当前套餐未开通此功能（{attr.Code}）"
            })
            { StatusCode = 403 };
        }
    }
}
