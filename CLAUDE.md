# MinBok

## 项目身份

MinBok 是一个**多租户 SaaS 预约系统**，包含三个子项目：

| 项目 | 目录 | 端口 | 使用者 |
|------|------|------|--------|
| 商户平台 (Vue 3) | `frontend/` | 7100 | 平台管理员 |
| 租户平台 (Vue 3) | `frontend-tenant/` | 7200 | 租户商家 |
| API (ASP.NET 8) | `backend/MinBok/` | 7300 | — |

## 核心约定

### 多租户
- `TenantContext` (Scoped) 保存当前租户 ID，从 `X-Tenant-Id` 请求头或 JWT `tenant_id` claim 解析
- 所有业务模型实现 `IMultiTenantEntity` 接口，查询自动拼接 `TenantId` 过滤
- `TenantMiddleware` 在请求管线中注入租户上下文
- `PermissionAuthorizationFilter` 对 tenant 用户跳过平台 RBAC 校验

### ID 生成
- Snowflake ID 用于所有业务表主键（`ISnowflakeEntity` 接口）
- `SnowflakeIdGenerator` 单例，workerId=1
- `AppDbContext.SaveChangesAsync` 自动为 `ISnowflakeEntity` 赋值未设置的 Id
- JSON 序列化中 long 转为 string（`LongToStringJsonConverter`），避免 JS 精度丢失

### 权限体系
- 平台：`[Permission("system:module:action")]` 特性标记，`PermissionAuthorizationFilter` 拦截
- 租户：`TenantRolePermission` 表存权限编码（`module:action`），`TenantRoleService.GetUserPermissions()` 查询
- 超级权限码 `*:*:*` 跳过所有校验
- 租户内置角色（店长/员工）的 `IsSystem = true`，不允许编辑和删除

### 服务分层
- `Controllers/System/` — 平台管理接口
- `Controllers/Biz/` — 租户业务接口
- `Controllers/Tenant/` — 租户自有管理接口
- `Services/System/` — 平台服务
- `Services/Biz/` — 业务服务
- `Services/Tenant/` — 租户服务

### 命名与代码风格
- 接口文件：`I*` 前缀（`IMultiTenantEntity`, `ISnowflakeEntity`）
- 控制器：`*Controller` 后缀，继承 `ControllerBase`
- 服务：`*Service` 后缀
- 默认不写注释，除非 WHY 不显而易见
- 默认不写 emoji

## 关键路径查询

### 前端文件
- 商户平台路由：`frontend/src/router/index.js`
- 租户平台路由：`frontend-tenant/src/router/index.js`
- 商户平台 API：`frontend/src/api/*.js`
- 租户平台 API：`frontend-tenant/src/api/*.js`
- 商户平台页面：`frontend/src/views/**/*.vue`
- 租户平台页面：`frontend-tenant/src/views/**/*.vue`

### 后端文件
- 入口与 DI 注册：`backend/MinBok/Program.cs`
- DbContext：`backend/MinBok/Data/AppDbContext.cs`
- 种子数据：`backend/MinBok/Data/DataSeeder.cs`
- 模型定义：`backend/MinBok/Models/*.cs`
- DTO：`backend/MinBok/DTOs/`
- 中间件：`backend/MinBok/Middleware/*.cs`
- 通用工具：`backend/MinBok/Common/*.cs`

### 常用 grep 模式
- 查找租户隔离：`grep -n "TenantId" backend/MinBok/Models/*.cs`
- 查找权限校验：`grep -rn "PermissionAttribute\|HasPerm\|GetUserPermissions" backend/MinBok/`
- 查找路由定义：`grep -rn "Route\|HttpGet\|HttpPost\|HttpPut\|HttpDelete" backend/MinBok/Controllers/`
- 查找服务注册：`grep -n "AddScoped\|AddSingleton" backend/MinBok/Program.cs`

## 常见任务命令

```bash
# === 后端 ===
cd backend/MinBok

# 构建
dotnet build

# 生成迁移
dotnet ef migrations add MigrationName

# 应用迁移
dotnet ef database update

# 回滚迁移
dotnet ef database update PreviousMigrationName

# 运行 API（端口 7300）
dotnet run

# 注意：迁移必须用 dotnet build 构建过再生成，不可用 --no-build

# === 前端 - 商户平台 ===
cd frontend
npm run dev     # 开发，端口 7100
npm run build   # 构建

# === 前端 - 租户平台 ===
cd frontend-tenant
npm run dev     # 开发，端口 7200
npm run build   # 构建
```

## 约束和边界

### 禁止操作
- **不要启动或停止 API 服务** — 用户自行管理
- 不要在构建时杀掉运行中的 API 进程
- 迁移禁止使用 `--no-build` 参数（会导致模型快照过时，生成错误的迁移）
- 不要创建文档文件（.md）除非用户明确要求

### 租户隔离规则
- 所有业务 Controller 需 `[Authorize]` 保护
- 业务 Service 中所有查询必须拼接 `TenantId` 过滤
- `TenantContext.TenantId` 可能为 null（平台端请求），使用前需判空
- 业务 Service 构造函数注入 `TenantContext` 时需 `!` 后缀（`TenantContext _tenantContext!`）

### 迁移注意事项
- `dotnet ef migrations add` 前必须先 `dotnet build` 成功
- 生成迁移后验证 `.cs` 文件只包含预期变更
- 迁移需在 `Program.cs` 中 `db.Database.Migrate()` 自动应用

### 命名空间冲突
- `MinBok.Services.Tenant` 子命名空间会与 `Models.Tenant` 类冲突
- 在 `Services/Tenant/` 和 `Services/System/` 中引用 `Tenant` 模型时需使用完全限定名 `Models.Tenant`

### 详细项目结构
详见 `project-struct.md`