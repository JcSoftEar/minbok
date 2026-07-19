using System.Reflection;
using MinBok.Attributes;
using MinBok.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace MinBok.Tests;

public class PackagePermissionTests
{
    [Fact]
    public void Attribute_Stores_Code()
    {
        var attr = new PackagePermissionAttribute("feature:schedule");
        Assert.Equal("feature:schedule", attr.Code);
    }

    [Fact]
    public void Attribute_CanBeApplied_ToClass()
    {
        var attrs = typeof(MockController).GetCustomAttributes(typeof(PackagePermissionAttribute), true);
        Assert.Single(attrs);
        Assert.Equal("feature:member", ((PackagePermissionAttribute)attrs[0]).Code);
    }

    [Fact]
    public void Attribute_CanBeApplied_ToMethod()
    {
        var method = typeof(MockController).GetMethod(nameof(MockController.SecuredAction))!;
        var attrs = method.GetCustomAttributes(typeof(PackagePermissionAttribute), true);
        Assert.Single(attrs);
        Assert.Equal("feature:schedule", ((PackagePermissionAttribute)attrs[0]).Code);
    }

    [Fact]
    public void Attribute_Is_Inherited()
    {
        var attrs = typeof(DerivedMockController).GetCustomAttributes(typeof(PackagePermissionAttribute), true);
        Assert.Single(attrs);
    }

    [PackagePermission("feature:member")]
    private class MockController
    {
        [PackagePermission("feature:schedule")]
        public void SecuredAction() { }

        public void UnsecuredAction() { }
    }

    private class DerivedMockController : MockController { }

    private class NoAttributeController
    {
        public void AnyAction() { }
    }
}
