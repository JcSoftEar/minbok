# 修复租户用户可访问系统级 API 的安全漏洞

## 安全问题

`PermissionAuthorizationFilter` 中以下代码导致租户用户跳过所有 RBAC 权限检查：
```csharp
if (context.HttpContext.User.FindFirst("user_type")?.Value == "tenant")
    return;
```
这使得租户用户可以访问系统级 API（如 `/api/v1/users`、`/api/v1/packages` 等）。

## 修复方案

创建 `SystemAdminOnlyAttribute` 过滤器，在系统级 Controller 上拦截租户用户。

### 修改文件

| 文件 | 操作 |
|------|------|
| `Attributes/SystemAdminOnlyAttribute.cs` | **新建** — 检查 `user_type` claim，租户用户返回 403 |
| `Controllers/System/UsersController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/RolesController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/PermissionsController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/StoreController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/TenantController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/TenantUserController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/PackageController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/TenantPermissionsController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/PackagePermissionsController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/TenantApprovalController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/FeatureToggleController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/AdminConfigController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/ConfigController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/ExceptionLogsController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/OperationLogsController.cs` | 添加 `[SystemAdminOnly]` |
| `Controllers/System/TenantPermController.cs` | 添加 `[SystemAdminOnly]` |

### 未修改的 Controller 说明

- `AuthController.cs` — 认证入口，不需要拦截
- `PublicController.cs` — 公共接口，`[AllowAnonymous]`

## 验证

`dotnet build` — 0 警告 0 错误，构建通过