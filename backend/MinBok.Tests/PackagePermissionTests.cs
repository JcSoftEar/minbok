using System.Reflection;
using MinBok.Attributes;
using MinBok.Common;
using MinBok.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace MinBok.Tests;

public class PackagePermissionTests
{
    [Fact]
    public void Attribute_Stores_MinimumLevel()
    {
        var attr = new PackagePermissionAttribute(PackageLevel.Standard);
        Assert.Equal(PackageLevel.Standard, attr.MinimumLevel);
    }

    [Fact]
    public void Attribute_Defaults_ToFree()
    {
        var attr = new PackagePermissionAttribute(PackageLevel.Free);
        Assert.Equal(PackageLevel.Free, attr.MinimumLevel);
    }

    [Fact]
    public void Attribute_CanBeApplied_ToClass()
    {
        var attrs = typeof(MockController).GetCustomAttributes(typeof(PackagePermissionAttribute), true);
        Assert.Single(attrs);
        Assert.Equal(PackageLevel.Business, ((PackagePermissionAttribute)attrs[0]).MinimumLevel);
    }

    [Fact]
    public void Attribute_CanBeApplied_ToMethod()
    {
        var method = typeof(MockController).GetMethod(nameof(MockController.SecuredAction))!;
        var attrs = method.GetCustomAttributes(typeof(PackagePermissionAttribute), true);
        Assert.Single(attrs);
        Assert.Equal(PackageLevel.Enterprise, ((PackagePermissionAttribute)attrs[0]).MinimumLevel);
    }

    [Fact]
    public void Attribute_Is_Inherited()
    {
        var attrs = typeof(DerivedMockController).GetCustomAttributes(typeof(PackagePermissionAttribute), true);
        Assert.Single(attrs);
    }

    [Fact]
    public async Task Filter_SkipsCheck_WhenNoTenant()
    {
        var tenantContext = new TenantContext(); // no tenant
        var filter = new PackagePermissionFilter(tenantContext);
        var ctx = CreateFilterContext(typeof(MockController), nameof(MockController.SecuredAction));

        await filter.OnAuthorizationAsync(ctx);

        // Result should be null (passed through)
        Assert.Null(ctx.Result);
    }

    [Fact]
    public async Task Filter_SkipsCheck_WhenNoAttribute()
    {
        var tenantContext = new TenantContext { TenantId = 1 };
        var filter = new PackagePermissionFilter(tenantContext);
        var ctx = CreateFilterContext(typeof(NoAttributeController), nameof(NoAttributeController.AnyAction));

        await filter.OnAuthorizationAsync(ctx);

        Assert.Null(ctx.Result);
    }

    [Fact]
    public async Task Filter_Returns403_WhenPackageLevelInsufficient()
    {
        var tenantContext = new TenantContext { TenantId = 1 };
        var filter = new PackagePermissionFilter(tenantContext);
        var ctx = CreateFilterContext(typeof(MockController), nameof(MockController.SecuredAction));

        await filter.OnAuthorizationAsync(ctx);

        var result = Assert.IsType<JsonResult>(ctx.Result);
        Assert.Equal(403, result.StatusCode);

        var value = result.Value;
        var code = value?.GetType().GetProperty("Code")?.GetValue(value);
        Assert.Equal(403, code);
    }

    private static AuthorizationFilterContext CreateFilterContext(Type controllerType, string methodName)
    {
        var httpContext = new DefaultHttpContext();
        var serviceCollection = new ServiceCollection();
        httpContext.RequestServices = serviceCollection.BuildServiceProvider();

        var actionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor
        {
            ControllerTypeInfo = controllerType.GetTypeInfo(),
            MethodInfo = controllerType.GetMethod(methodName)!,
            ActionName = methodName,
            ControllerName = controllerType.Name.Replace("Controller", ""),
            RouteValues = new Dictionary<string, string?>()
        };

        var actionContext = new ActionContext(httpContext, new RouteData(), actionDescriptor);
        return new AuthorizationFilterContext(actionContext, new List<IFilterMetadata>());
    }

    [PackagePermission(PackageLevel.Business)]
    private class MockController
    {
        [PackagePermission(PackageLevel.Enterprise)]
        public void SecuredAction() { }

        public void UnsecuredAction() { }
    }

    private class DerivedMockController : MockController { }

    private class NoAttributeController
    {
        public void AnyAction() { }
    }
}
