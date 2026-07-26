using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MinBok.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class SystemAdminOnlyAttribute : Attribute, IAsyncAuthorizationFilter
{
    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var userType = context.HttpContext.User.FindFirst("user_type")?.Value;
        if (userType == "tenant")
        {
            context.Result = new JsonResult(new
            {
                Code = 403,
                Message = "无权限访问系统管理功能"
            }) { StatusCode = 403 };
        }
        return Task.CompletedTask;
    }
}