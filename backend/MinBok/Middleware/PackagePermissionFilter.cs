using Microsoft.AspNetCore.Mvc.Filters;

namespace MinBok.Middleware;

public class PackagePermissionFilter : IAsyncAuthorizationFilter
{
    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        // Package permission check is disabled. All [PackagePermission] attributes are ignored.
        return Task.CompletedTask;
    }
}