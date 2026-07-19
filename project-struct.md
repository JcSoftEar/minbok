# MinBok 项目结构

## 三个子项目

| 目录 | 项目 | 端口 | 使用者 | 说明 |
|------|------|------|--------|------|
| `frontend/` | 商户平台 | 7100 | 平台管理员 | 管理后台（系统管理、用户角色、租户管理、日志等） |
| `frontend-tenant/` | 租户平台 | 7200 | 租户商家 | 商家端（门店管理、服务配置、员工管理等） |
| `backend/MinBok/` | API | 7300 | — | 后端接口 |
| `minbok-miniapp/` | C 端小程序 | 5173 | 终端用户 | 基于 uni-app 的微信小程序/H5 |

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

**Client/** — C 端小程序接口
- `ClientAuthController.cs` — 客户登录/注册/个人资料（路由前缀 `api/v1/client/auth`）
- `ClientTenantController.cs` — 租户公开信息（`api/v1/client/tenant`）
- `ClientStoreController.cs` — 门店列表/详情（`api/v1/client/stores`）
- `ClientServiceController.cs` — 服务分类/项目（`api/v1/client/services`）
- `ClientStaffController.cs` — 员工列表/排班（`api/v1/client/staff`）
- `ClientReservationController.cs` — 我的预约/创建/取消（`api/v1/client/reservations`）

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

**Client/** — C 端服务
- `ClientAuthService.cs` — 手机号验证码登录、客户信息管理
- `ClientBizService.cs` — 公开查询（门店/服务/员工/排班）
- `ClientReservationService.cs` — 预约 CRUD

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

## 前端结构 — C 端小程序 (`minbok-miniapp/`)

### 技术栈
- uni-app + Vue 3 + Vite + TypeScript
- UI 库：uView Plus
- 状态管理：Pinia
- 编译目标：微信小程序 (`mp-weixin`) + H5

### 页面路由
| 路径 | 页面 | 功能 |
|------|------|------|
| `/pages/index/index` | 首页 | 门店列表 + 租户头部 |
| `/pages/login/index` | 登录 | 手机号+验证码登录（60s 倒计时） |
| `/pages/profile/index` | 个人中心 | 头像昵称、菜单（我的预约/编辑资料/退出） |
| `/pages/store/detail` | 门店详情 | 门店信息 + 查看服务/预约按钮 |
| `/pages/service/list` | 服务列表 | 服务项目列表 |
| `/pages/booking/create` | 创建预约 | 占位页 |
| `/pages/booking/success` | 预约成功 | 成功页 + 导航按钮 |
| `/pages/order/list` | 我的预约 | 按状态 Tab 分组的预约列表 |
| `/pages/order/detail` | 预约详情 | 完整预约信息 + 取消按钮 |

### TabBar 配置
- 首页 (`pages/index/index`)
- 预约 (`pages/order/list`)
- 我的 (`pages/profile/index`)

### 目录结构
```
src/
├── api/                    # 按模块拆分
│   ├── auth.ts            # sendSmsCode / login / getProfile / updateProfile
│   ├── tenant.ts          # getInfo
│   ├── store.ts           # getStores / getStoreDetail
│   ├── service.ts         # getCategories / getItems
│   ├── staff.ts           # getStaff / getSchedules
│   └── reservation.ts     # getMine / getDetail / create / cancel
├── store/                 # Pinia 状态管理
│   ├── auth.ts            # token + 客户信息 + 登录/登出
│   └── tenant.ts          # 租户上下文
├── utils/
│   ├── request.ts         # uni.request Promise 封装 + 拦截器
│   └── format.ts          # 日期/价格/状态格式化
├── types/
│   ├── api.d.ts           # ApiResponse<T> 等通用类型
│   └── models.d.ts        # 业务模型类型
├── pages/                 # 9 个业务页面
├── App.vue                # 入口（onLaunch 启动流程）
├── main.ts                # 注册 Pinia + uView Plus
├── pages.json             # 页面注册 + tabBar + easycom
├── manifest.json          # mp-weixin.appid 占位
└── uni.scss               # 导入 uview-plus 主题变量
```

### 关键文件
- `src/utils/request.ts` — 基于 `uni.request` 封装，自动注入 `Authorization` + `X-Tenant-Id` 头；401 跳登录、410 套餐到期弹窗
- `src/store/auth.ts` — token 持久化、手机号登录、个人资料管理
- `src/store/tenant.ts` — 租户信息缓存
- `src/App.vue` — 启动时解析 URL tenantId、拉取租户信息、校验 token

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