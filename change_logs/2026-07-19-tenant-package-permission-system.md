# 套餐-租户权限绑定体系改造

**日期**: 2026-07-19
**类型**: 重大架构变更
**影响范围**: 后端权限系统、商户平台、租户平台

## 背景

MinBok 租户平台原有权限体系存在三个核心问题：

1. **没有权限目录** - 租户端权限编码（如 `store:view`）散落在 `DataSeeder.cs` 和 `TenantService.cs` 的硬编码里，没有结构化的目录表
2. **套餐与权限脱钩** - 套餐仅通过 6 个 bool 字段（`HasSchedule`/`HasMember`/`HasCard`/`HasMarketing`/`HasReport`/`HasMultiStore`）做粗粒度功能开关，无法精细控制各模块的操作权限
3. **`PackagePermissionFilter` 是死的** - 中间件中 `tenantPackageLevel` 硬编码为 `PackageLevel.Free`，从未真正实现

## 改造方案

将权限体系重构为三层结构：

```
权限目录 (sys_tenant_permission)  ← 超管维护，支持代码自动扫描 + 手动 CRUD
        ↓ 套餐绑定
套餐权限 (sys_package_permission)  ← 超管勾选
        ↓ 租户继承
租户角色权限 (sys_tenant_role_permission, 已存在)  ← 租户管理员分配，只能选套餐内的
```

## 数据模型变更

### 新建表

#### `sys_tenant_permission`（租户平台权限目录）

| 字段 | 类型 | 说明 |
|---|---|---|
| Id | long | Snowflake 主键 |
| ParentId | long | 父节点 |
| Code | string(100) | 唯一编码，如 `store:view` / `feature:schedule` |
| Name | string(50) | 显示名 |
| Type | byte | 0=菜单 1=按钮 2=功能开关 |
| Module | string(50) | 模块名 |
| Action | string(50)? | 操作名 |
| Path / Icon / Sort / Visible / Status | - | UI 元数据 |

唯一索引：`Code`。索引：`ParentId`。

#### `sys_package_permission`（套餐-权限绑定）

| 字段 | 类型 | 说明 |
|---|---|---|
| Id | long | Snowflake 主键 |
| PackageId | long | FK 到 sys_package |
| PermissionCode | string(100) | 权限编码 |
| CreateTime | DateTime | |

唯一索引：`(PackageId, PermissionCode)`。

### 删除字段

`sys_tenant_info` 表删除 6 个 bool 字段：
- `HasSchedule` → `feature:schedule`
- `HasMember` → `feature:member`
- `HasCard` → `feature:card`
- `HasMarketing` → `feature:marketing`
- `HasReport` → `feature:report`
- `HasMultiStore` → `feature:multi-store`

## 后端变更

### 新增文件

| 文件 | 用途 |
|---|---|
| `Models/TenantPermission.cs` | 权限目录模型 |
| `Models/PackagePermission.cs` | 套餐-权限绑定模型 |
| `Attributes/TenantPermissionAttribute.cs` | 租户权限特性 |
| `Services/System/TenantPermissionService.cs` | 目录服务（含 SyncFromCode 反射扫描） |
| `Services/System/PackagePermissionService.cs` | 套餐权限服务 |
| `Middleware/TenantPermissionFilter.cs` | 租户权限过滤器 |
| `Controllers/System/TenantPermissionsController.cs` | 目录控制器 |
| `Controllers/System/PackagePermissionsController.cs` | 套餐权限控制器 |

### 重写文件

- `Attributes/PackagePermissionAttribute.cs` - 参数从 `PackageLevel` 改为 `string code`
- `Middleware/PackagePermissionFilter.cs` - 实际查询 `sys_package_permission`，不再硬编码
- `Data/DataSeeder.cs` - 新增 `EnsureTenantPermissionCatalogAsync()`，填充 47 项目录 + 5 套餐绑定

### 修改文件

- `Models/Tenant.cs` - 删除 6 个 bool 字段
- `Services/System/TenantService.cs` - `Create()` 时从套餐复制全部权限到店长角色
- `Services/Tenant/TenantRoleService.cs`
  - `GetUserPermissions()` - 租户管理员（RoleId=null）返回套餐内全部权限
  - `SetPermissions()` - 过滤掉套餐外的 code，防止前端绕过
  - 新增 `GetAssignablePermissions(roleId)` - 返回受套餐约束的可分配权限树
- `Services/Tenant/TenantAuthService.cs` - `GetTenantMenus` 用 `feature:*` 权限码替代 bool 判断
- `Services/Biz/ScheduleService.cs` - 删除 `HasSchedule` 检查（改由 Controller 拦截）
- `Services/Biz/StaffService.cs` - 删除 `HasSchedule` 检查
- `DTOs/ApiResponse.cs` - 移除 `UpdateTenantRequest` 中 6 个 bool 字段
- `Program.cs` - 注册新 Service 和 Filter
- `Controllers/Biz/*.cs` - 7 个控制器全量标记 `[TenantPermission]`（约 30 个方法）
- `Controllers/Tenant/*.cs` - 3 个控制器全量标记 `[TenantPermission]`（约 12 个方法）
- `Controllers/System/PackageController.cs` - 移除旧的 `[PackagePermission(PackageLevel.Free)]`

### 新增接口

```
GET    /api/v1/system/tenant-permissions/tree         # 目录树
GET    /api/v1/system/tenant-permissions/list          # 平铺
POST   /api/v1/system/tenant-permissions               # 新建
PUT    /api/v1/system/tenant-permissions/{id}          # 编辑
DELETE /api/v1/system/tenant-permissions/{id}          # 删除
POST   /api/v1/system/tenant-permissions/sync          # 从代码同步

GET    /api/v1/system/package-permissions?packageId=X  # 查询套餐绑定的权限树（带 isChecked）
PUT    /api/v1/system/package-permissions/{packageId}  # 全量更新绑定

GET    /api/v1/tenant/roles/{id}/assignable-permissions  # 受套餐约束的可分配权限树
```

## 前端变更

### 商户平台

| 文件 | 变更 |
|---|---|
| `src/api/tenant-permission.js` | 新建 - 目录 API |
| `src/api/package-permission.js` | 新建 - 套餐绑定 API |
| `src/views/system/tenant-permission/index.vue` | 新建 - 权限目录管理页（树形表格 + 同步按钮 + CRUD 弹窗） |
| `src/views/system/package/index.vue` | 编辑弹窗改为 Tab 布局："基本信息" + "权限绑定"（el-tree 勾选） |
| `src/router/index.js` | 添加 `/system/tenant-permissions` 路由 |

### 租户平台

| 文件 | 变更 |
|---|---|
| `src/api/tenant-roles.js` | 新增 `getAssignablePermissions(id)` |
| `src/views/tenant/role/index.vue` | 删除硬编码的 `allPermissions`，改从 `assignable-permissions` 接口拉取 |

## 种子数据

### 权限目录（sys_tenant_permission，47 项）

- **6 项功能开关**（Type=2）：`feature:schedule` / `feature:member` / `feature:card` / `feature:marketing` / `feature:report` / `feature:multi-store`
- **40 项模块操作**（Type=0/1）：14 个模块（category/service/staff/schedule/store/reservation/customer/member/card/marketing/report/user/role/settings）各 1-4 个操作

### 套餐-权限绑定（sys_package_permission）

| 套餐 | PackageId | 权限数 | 主要新增 |
|---|---|---|---|
| 免费版 | 1 | 12 | 基础查看 + category/service 创建编辑 |
| 基础版 | 2 | 19 | + 删除 + staff/schedule CRUD + feature:schedule |
| 标准版 | 3 | 27 | + staff:delete + reservation/customer CRUD + report + feature:report |
| 商务版 | 4 | 39 | + member/card CRUD + store CRUD + feature:member/card |
| 企业版 | 5 | 46 | + marketing CRUD + feature:marketing/multi-store |

## 迁移策略

### 迁移 1：`AddTenantPermissionSystem`（已应用）
- 仅更新 sys_user 密码哈希（无害）
- 此迁移原计划建表，因生成时构建陈旧导致内容缺失，后续由迁移 2 补全

### 迁移 2：`AddTenantPermissionTables`（已应用）
- 创建 `sys_tenant_permission` 和 `sys_package_permission` 表
- 插入新权限 47-53（含 `system:tenant-permission:*` 和 `system:package:permission`）
- 添加角色权限映射
- 应用后 DataSeeder 自动填充目录和套餐绑定

### 迁移 3：`DropTenantBoolFields`（待用户应用）
- 删除 `sys_tenant_info` 表的 6 个 bool 字段
- 用户需手动 `DELETE FROM sys_tenant_role_permission;` 清空旧数据
- 现有租户店长角色权限为空，需手动重新分配（按设计不补齐）

## 验证

- ✅ 后端 `dotnet build` 编译通过（0 错误，3 个无关警告）
- ✅ 商户平台 `npm run build` 构建通过
- ✅ 租户平台 `npm run build` 构建通过
- ✅ 所有 Biz/Tenant 控制器（10 个文件，约 42 个方法）已标记 `[TenantPermission]`
- ✅ ScheduleController 类级别标记 `[PackagePermission("feature:schedule")]`
- ✅ 不再有任何代码引用 `HasSchedule` / `HasMember` / `HasCard` / `HasMarketing` / `HasReport` / `HasMultiStore`

## 注意事项

1. **现有租户店长权限为空** - 按设计不补齐，超管或租户管理员需手动重新分配（或后续另写一次性补齐脚本）
2. **TenantRolePermission 表需手动清空** - 用户运行迁移 3 前需执行 `DELETE FROM sys_tenant_role_permission;` 清空旧数据
3. **新创建租户自动复制套餐权限** - `TenantService.Create()` 调用 `PackagePermissionService.GetAllowedCodes()` 复制全部权限到店长角色
4. **租户管理员 (RoleId=null) 自动拥有套餐内全部权限** - `TenantRoleService.GetUserPermissions()` 直接查询 `sys_package_permission` 返回
5. **租户角色权限编辑受套餐约束** - `SetPermissions()` 过滤掉不在套餐内的 code，前端绕过也安全
