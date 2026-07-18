# MinBok 项目结构

## 三个子项目

| 目录 | 项目 | 端口 | 使用者 | 说明 |
|------|------|------|--------|------|
| `frontend/` | 商户平台 | 7100 | 平台管理员 | 管理后台（系统管理、用户角色、租户管理、日志等） |
| `frontend-tenant/` | 租户平台 | 7200 | 租户商家 | 商家端（门店管理、服务配置、员工管理等） |
| `backend/MinBok/` | API | 7300 | — | 后端接口 |

## 后端结构 (`backend/MinBok/`)

### Controllers/ 按业务域分三个子目录

**System/** — 平台管理端
- `AuthController.cs` — 登录/登出/菜单/个人资料
- `ConfigController.cs` — 系统配置
- `ExceptionLogsController.cs` — 异常日志
- `OperationLogsController.cs` — 操作日志
- `PackageController.cs` — 套餐管理
- `PermissionsController.cs` — 权限管理
- `RolesController.cs` — 角色管理
- `StoreController.cs` — 门店管理（平台视角）
- `TenantController.cs` — 租户管理
- `TenantUserController.cs` — 租户用户管理
- `UsersController.cs` — 平台用户管理

**Biz/** — 业务模块（租户业务）
- `CustomerController.cs` — 客户管理
- `ReservationController.cs` — 预约管理
- `ScheduleController.cs` — 排班管理
- `ServiceCategoryController.cs` — 服务分类
- `ServiceItemController.cs` — 服务项目
- `StaffController.cs` — 员工管理
- `StoreResourceController.cs` — 门店资源

**Tenant/** — 租户自有管理
- `TenantRoleController.cs` — 租户角色管理
- `TenantStoreController.cs` — 租户门店管理
- `TenantUserTenantController.cs` — 租户用户管理

### Services/ 按业务域分三个子目录

**System/** — 平台服务
- `AuthService.cs` — 平台认证
- `ConfigService.cs` — 配置
- `LogService.cs` — 日志
- `PackageService.cs` — 套餐
- `PermissionService.cs` — 权限
- `RedisService.cs` — Redis
- `RoleService.cs` — 角色
- `StoreService.cs` — 门店
- `TenantService.cs` — 租户（含自动创建管理员+默认角色）
- `TenantUserService.cs` — 租户用户
- `UserService.cs` — 用户

**Biz/** — 业务服务
- `CustomerService.cs` — 客户
- `ReservationService.cs` — 预约
- `ScheduleService.cs` — 排班
- `ServiceCategoryService.cs` — 服务分类
- `ServiceItemService.cs` — 服务项目
- `StaffService.cs` — 员工
- `StoreResourceService.cs` — 门店资源

**Tenant/** — 租户服务
- `TenantAuthService.cs` — 租户认证
- `TenantRoleService.cs` — 租户角色

### Models/ (21 个模型)
- `Tenant.cs` — 租户
- `TenantUser.cs` — 租户用户
- `TenantRole.cs` — 租户角色 (含 IsSystem 标记)
- `TenantRolePermission.cs` — 租户角色权限关联
- `User.cs`, `Role.cs`, `Permission.cs`, `UserRole.cs`, `RolePermission.cs` — 平台 RBAC
- `Store.cs` — 门店 (tenant-scoped)
- `ServiceCategory.cs`, `ServiceItem.cs`, `StoreServiceItem.cs` — 服务类目
- `Staff.cs`, `StaffSchedule.cs` — 员工与排班
- `Customer.cs`, `Reservation.cs`, `ReservationItem.cs` — 预约
- `Config.cs` — 系统配置
- `Package.cs` — 套餐
- `OperationLog.cs`, `ExceptionLog.cs` — 日志

### Common/
- `SnowflakeIdGenerator.cs` — Snowflake ID 生成器
- `ISnowflakeEntity.cs` — Snowflake 实体接口
- `TenantContext.cs` — 租户上下文（Scoped）
- `IMultiTenantEntity.cs` — 多租户实体接口
- `LongToStringJsonConverter.cs` — long 转 string JSON 序列化
- `PackageLevel.cs` — 套餐等级枚举

### Middleware/
- `TenantMiddleware.cs` — 租户解析
- `ExceptionMiddleware.cs` — 全局异常处理
- `OperationLogMiddleware.cs` — 操作日志记录
- `PermissionAuthorizationFilter.cs` — 权限校验 Filter（tenant 用户跳过）
- `PackagePermissionFilter.cs` — 套餐权限校验

### 其他关键文件
- `Program.cs` — 入口（DI 注册、中间件管线、数据库迁移、CORS、JWT）
- `Data/AppDbContext.cs` — EF Core DbContext
- `Data/DataSeeder.cs` — 种子数据（含 EnsureDefaultTenantRolesAsync）
- `DTOs/` — 请求/响应 DTO

## 前端结构 — 商户平台 (`frontend/`)

### 路由
| 路径 | 页面 | 文件 |
|------|------|------|
| `/login` | 登录 | `views/login/index.vue` |
| `/dashboard` | 首页 | `views/dashboard/index.vue` |
| `/system/users` | 用户管理 | `views/system/user/index.vue` |
| `/system/roles` | 角色管理 | `views/system/role/index.vue` |
| `/system/permissions` | 权限管理 | `views/system/permission/index.vue` |
| `/system/settings` | 系统设置 | `views/system/settings/index.vue` |
| `/system/tenants` | 租户管理 | `views/system/tenant/index.vue` |
| `/system/tenant-users` | 租户用户管理 | `views/system/tenant-user/index.vue` |
| `/system/stores` | 门店管理 | `views/system/store/index.vue` |
| `/system/packages` | 套餐管理 | `views/system/package/index.vue` |
| `/logs/operation` | 操作日志 | `views/logs/operation/index.vue` |
| `/logs/exception` | 异常日志 | `views/logs/exception/index.vue` |
| `/profile` | 个人中心 | `views/profile/index.vue` |

### 核心文件
- `router/index.js` — 路由配置
- `stores/auth.js` — 认证状态
- `stores/app.js` — 应用状态（菜单、侧栏）
- `api/*.js` — API 接口层
- `layouts/` — AppLayout, Navbar, Sidebar, SidebarMenuItem
- `utils/request.js` — axios 封装
- `directives/permission.js` — 权限指令

## 前端结构 — 租户平台 (`frontend-tenant/`)

### 路由
| 路径 | 页面 | 文件 |
|------|------|------|
| `/login` | 登录 | `views/login/index.vue` |
| `/dashboard` | 首页 | `views/dashboard/index.vue` |
| `/tenant/stores` | 门店管理 | `views/tenant/store/index.vue` |
| `/tenant/services/categories` | 服务分类 | `views/tenant/service/category.vue` |
| `/tenant/services/items` | 服务项目 | `views/tenant/service/item.vue` |
| `/tenant/services/staff` | 员工管理 | `views/tenant/service/staff.vue` |
| `/tenant/services/schedule` | 排班管理 | `views/tenant/service/schedule.vue` |
| `/tenant/users` | 用户管理 | `views/tenant/user/index.vue` |
| `/tenant/roles` | 角色管理 | `views/tenant/role/index.vue` |
| `/tenant/settings` | 设置 | `views/tenant/settings/index.vue` |
| `/tenant/reservations` | 预约管理 | `views/tenant/reservation/index.vue` |
| `/tenant/customers` | 客户管理 | `views/tenant/customer/index.vue` |
| `/profile` | 个人中心 | `views/profile/index.vue` |

### 核心文件
- `router/index.js` — 路由配置（含动态路由 push）
- `stores/auth.js` — 认证状态（含菜单生成）
- `api/*.js` — API 接口层
- `layouts/` — AppLayout, Navbar, Sidebar, SidebarMenuItem
- `utils/request.js` — axios 封装
- `directives/permission.js` — 权限指令

## 权限体系

### 平台权限
- `PermissionAttribute` 标记在 Controller/Action 上
- `PermissionAuthorizationFilter` 拦截校验（tenant 用户跳过）
- 权限格式: `system:module:action` (如 `system:tenant:view`)
- 超级权限: `*:*:*`

### 租户权限
- `TenantRolePermission` 存储权限编码
- 权限格式: `module:action` (如 `store:view`, `category:create`)
- 店长角色默认拥有 16 个服务管理权限
- 菜单侧栏根据 `HasPerm()` 动态生成

## API 端点风格
- 基础路径: `/api/v1/{controller}`
- 响应格式: `ApiResponse` (Code, Message, Data, Total)
- 认证: JWT Bearer Token
- 平台用户: `user_type` claim 不传或为空
- 租户用户: `user_type = "tenant"`, `tenant_id` claim