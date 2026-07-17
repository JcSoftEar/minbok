using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using MinBok.Attributes;
using MinBok.Common;

namespace MinBok.Middleware;

public class PackagePermissionFilter : IAsyncAuthorizationFilter
{
    private readonly TenantContext _tenantContext;

    public PackagePermissionFilter(TenantContext tenantContext)
    {
        _tenantContext = tenantContext;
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

        // If no tenant is set (platform admin), skip package check
        if (!_tenantContext.HasTenant) return;

        // TODO: Resolve tenant's actual package level from TenantService
        // For now, only basic validation exists — full implementation when TenantService is built
        var tenantPackageLevel = PackageLevel.Free;

        if (tenantPackageLevel < attr.MinimumLevel)
        {
            context.Result = new JsonResult(new
            {
                Code = 403,
                Message = $"当前套餐不支持此功能，需升级至 {attr.MinimumLevel} 及以上套餐"
            })
            { StatusCode = 403 };
        }
    }
}
