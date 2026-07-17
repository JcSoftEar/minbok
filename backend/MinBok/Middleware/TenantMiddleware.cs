using System.Security.Claims;
using MinBok.Common;

namespace MinBok.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, TenantContext tenantContext)
    {
        // Priority 1: JWT claim (set during merchant login)
        var tenantClaim = context.User?.FindFirst("tenant_id");
        if (tenantClaim != null && long.TryParse(tenantClaim.Value, out var tidFromClaim))
        {
            tenantContext.TenantId = tidFromClaim;
            context.Items["TenantId"] = tidFromClaim;
            await _next(context);
            return;
        }

        // Priority 2: X-Tenant-Id header
        if (context.Request.Headers.TryGetValue("X-Tenant-Id", out var headerValue)
            && long.TryParse(headerValue, out var tidFromHeader))
        {
            tenantContext.TenantId = tidFromHeader;
            context.Items["TenantId"] = tidFromHeader;
        }

        await _next(context);
    }
}
