# 租户登录 + 阶段三（预约资源配置）

## 改动说明

### 背景
租户用户（商家员工）无法独立登录使用系统。需要实现租户 JWT 登录，让租户可以自行配置服务分类、服务项目、员工资料等预约资源。

### 阶段 A — 租户登录

#### 后端

| 文件 | 操作 | 说明 |
|------|------|------|
| `Services/AuthService.cs` | 修改 | `GenerateToken()` 增加 `user_type: "admin"` claim |
| `Services/TenantAuthService.cs` | 新建 | 租户登录、根据 Package feature flags 动态构建菜单、获取/修改资料、改密码 |
| `Controllers/AuthController.cs` | 修改 | 新增 `POST /api/v1/auth/tenant-login` 端点；`GET menus`、`GET profile`、`PUT profile`、`PUT password` 根据 `user_type` claim 路由到 TenantAuthService |
| `Middleware/PermissionAuthorizationFilter.cs` | 修改 | 租户用户直接跳过 RBAC 权限校验 |
| `DTOs/ApiResponse.cs` | 修改 | 新增 `TenantLoginRequest`、`TenantLoginResponse`、`TenantUserInfo`、`UpdateTenantProfileRequest` |
| `Program.cs` | 修改 | 注册 `TenantAuthService`、4个 Phase B 服务 |

#### 前端

| 文件 | 操作 | 说明 |
|------|------|------|
| `src/stores/auth.js` | 修改 | 新增 `userType` 状态、`tenantLogin()` action、`isTenant`/`tenantName`/`realName` getter |
| `src/api/auth.js` | 修改 | 新增 `tenantLogin()` API |
| `src/views/login/index.vue` | 修改 | 添加「平台登录 / 商家登录」切换 tabs，根据登录类型调用不同 API |
| `src/router/index.js` | 修改 | 新增 5 个 tenant/* 路由；路由守卫保留 |
| `src/main.js` | 修改 | 注册 `v-permission` 指令（之前未注册导致权限按钮始终显示） |
| `src/directives/permission.js` | 新建 | v-permission 指令实现，调用 auth store 的 hasPermission |

### 阶段 B — 预约资源管理

#### 后端模型（新建 4 张表）

| 表 | 模型 | 关键字段 |
|-----|------|----------|
| `sys_service_category` | `ServiceCategory` | TenantId, Name, Sort, Status |
| `sys_service_item` | `ServiceItem` | TenantId, CategoryId, Name, Duration, Price, OriginalPrice, Description, ImageUrl, Status |
| `sys_staff` | `Staff` | TenantId, StoreId, Name, Phone, Avatar, Title, Description, Status |
| `sys_store_service` | `StoreServiceItem` | TenantId, StoreId, ServiceItemId, Price(override), Duration(override), Status |

**API 端点：**
- `GET/POST /api/v1/service-categories` + `GET /api/v1/service-categories/all`
- `GET/POST /api/v1/service-items`
- `GET/POST /api/v1/staff` + `GET /api/v1/staff/all`
- `GET/POST /api/v1/store-services`

所有 Phase B 控制器不使用 `[Permission]` 属性，租户通过 JWT `tenant_id` claim 自动数据隔离。包含套餐限制检查（MaxServices/MaxStaff）。

#### 前端页面

| 页面 | 路径 | 功能 |
|------|------|------|
| `views/tenant/store/index.vue` | `/tenant/stores` | 门店管理（CURD） |
| `views/tenant/service/category.vue` | `/tenant/services/categories` | 服务分类（CRUD） |
| `views/tenant/service/item.vue` | `/tenant/services/items` | 服务项目（CRUD，含分类筛选） |
| `views/tenant/service/staff.vue` | `/tenant/services/staff` | 员工管理（CRUD，含门店筛选） |
| `views/tenant/settings/index.vue` | `/tenant/settings` | 基本信息编辑 + 修改密码 |

## 租户菜单结构（后端 TenantAuthService 根据 Package 特性动态生成）
- `/dashboard` — 首页（always）
- `/tenant/stores` — 门店管理（always）
- 服务管理分组：服务分类 / 服务项目 / 员工管理（always）
- `/tenant/settings` — 设置（always）
- 条件菜单：预约管理(HasSchedule)、会员管理(HasMember)、营销(HasMarketing)、报表(HasReport)

## 架构要点
- 复用 `/api/v1/auth/*` 端点，不新建独立控制器
- 后端根据 JWT 的 `user_type` claim 路由到不同逻辑
- 平台用户 JWT：`user_type: "admin"`, `NameIdentifier`=User.Id
- 租户用户 JWT：`user_type: "tenant"`, `tenant_id`, `NameIdentifier`=TenantUser.Id (12h 过期)
- TenantMiddleware 从 JWT 提取 `tenant_id`，EF Core Global Query Filter 自动隔离数据
- 租户菜单动态生成，不回写 Permission 表
- 新增租户角色/权限系统：TenantRole + TenantRolePermission 表，TenantUser 增加 RoleId
- 租户菜单按角色权限动态过滤，无权限菜单自动隐藏
- 租户用户管理 API：`/api/v1/tenant/users`（租户内），角色管理 API：`/api/v1/tenant/roles`
- 菜单名已全部改为中文

## 验证方式
1. 启动后端，Swagger 测试 `POST /api/v1/auth/tenant-login`
2. 用租户 JWT 调 `GET /api/v1/auth/menus` — 确认只返回租户菜单
3. 前端登录页切换到商家登录，用租户账号登录
4. 确认侧边栏只显示租户菜单
5. 平台管理员登录确认不受影响
6. Phase 3 CRUD 接口逐一测试
7. 前端服务分类/项目/员工页面增删改查
8. 租户角色/权限管理增删改查
9. 租户菜单权限过滤验证（不同角色看到不同菜单）
