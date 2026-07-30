# OpenCode 审查问题修复任务

## 任务概述
修复 OpenCode 审查发现的 12 个问题，优先级从高到低。

---

## 高危问题（必须修复）

### 1. 【越权/资损】租户可自助免费升级套餐
**文件**: `backend/MinBok/Controllers/Tenant/TenantSettingsController.cs`
**问题**: `POST /api/v1/tenant/settings/upgrade` 允许租户自行选择任意更高套餐，无支付校验、无平台审批，且 `ExpireTime` 由前端传入
**修复方案**:
- 租户端改为发送"升级申请"（记录到数据库）
- 或者简化方案：后端校验 ExpireTime 不能超过1年，且套餐等级必须大于当前等级
- 建议采用简化方案，后续再做审批流程

### 2. 【越权】套餐等级判定错误
**文件**: `backend/MinBok/Controllers/Tenant/TenantSettingsController.cs`
**问题**: `newPackage.Id <= tenant.PackageId` 用 PackageId（自增主键）比较等级，应改用 `Level` 字段
**修复方案**:
- 先查询当前租户的 Package，获取 Level
- 改为 `if (newPackage.Level <= currentPackage.Level)`
- 返回更清晰的错误信息"只能升级到更高等级的套餐"

### 3. 【数据泄露】Config GET 接口完全匿名可读
**文件**: `backend/MinBok/Controllers/System/ConfigController.cs`
**问题**: `GET /api/v1/config` 标注 `[AllowAnonymous]`，返回所有配置项（含钉钉 webhook 密钥等敏感信息）
**修复方案**:
- 去掉 `[AllowAnonymous]`，改为 `[Authorize]`（租户/平台均可读）
- 或者创建白名单，只返回非敏感配置项
- 建议采用 `[Authorize]` 方案，最简单安全

### 4. 【回归Bug】注册时管理员未绑定店长角色
**文件**: `backend/MinBok/Controllers/System/AuthController.cs`
**问题**: 本次提交删除了 `tenantUser.RoleId = managerRole.Id;`，导致新租户登录后可能无任何菜单权限
**修复方案**:
- 恢复 `tenantUser.RoleId = managerRole.Id;`
- 位置：在 `_db.TenantRoles.Add(staffRole); await _db.SaveChangesAsync();` 之后
- 注意：要在创建 role 并 SaveChanges 之后再设置 RoleId

---

## 中危问题

### 5. 【并发安全】Upgrade 套餐升级非原子
**文件**: `backend/MinBok/Controllers/Tenant/TenantSettingsController.cs`
**问题**: 连续两次 `SaveChangesAsync`（先改 tenant，再改权限），未包裹事务
**修复方案**:
- 使用 `await _db.Database.BeginTransactionAsync()` 包裹整段代码
- 参考 `TenantPermService.CopyFromPackage` 的事务写法
- 任何一步失败则回滚

### 6. 【并发安全】注册接口租户编码生成存在竞态
**文件**: `backend/MinBok/Controllers/System/AuthController.cs`
**问题**: `maxCode+1` 查询与插入之间无锁/唯一约束校验循环，高并发下多个请求拿到相同 tenantCode
**修复方案**:
- 数据库层对 `TenantCode` 加唯一索引（需要 EF migration）
- 插入时捕获 `DbUpdateException`（唯一约束冲突）再重算
- 或者使用数据库序列生成

### 7. 【多租户隔离】TenantSettingsController 未走 TenantContext
**文件**: `backend/MinBok/Controllers/Tenant/TenantSettingsController.cs`
**问题**: 直接用 JWT claim 的 tenant_id，绕过项目约定的 TenantContext
**修复方案**:
- 注入 `TenantContext`
- 用 `_tenantContext.GetRequiredTenantId()` 替代 `GetTenantIdFromClaim()`
- 删除 `GetTenantIdFromClaim()` 方法

### 8. 【性能】TenantService.GetList N+1 子查询
**文件**: `backend/MinBok/Services/System/TenantService.cs`
**问题**: 对每行 tenant 在 Select 内嵌了 6 个 `PackageFeatures.Any(...)` 子查询
**修复方案**:
- 先 `Include(t => t.Package).ThenInclude(p => p.Features)` 一次性取出
- 或在应用层按 PackageId 分组批量查询后内存组装
- 建议采用 Include 方案

---

## 低危/代码质量问题

### 9. 【逻辑正确性】仪表盘趋势图大量假数据
**文件**: `frontend/src/views/dashboard/index.vue`
**问题**: 营收趋势、服务类型分布、租户增长、TOP5 活跃租户均为硬编码 mock
**修复方案**:
- 后端 `PlatformDashboardService` 补齐图表数据接口
- 或者在前端明确标注"示例数据"避免误导
- 建议先标注"示例数据"，后续再补齐真实数据

### 10. 【异常处理】Upgrade 未校验套餐等级关系
**文件**: `backend/MinBok/Controllers/Tenant/TenantSettingsController.cs`
**问题**: 未校验新套餐与当前套餐的等级关系（与问题2相关）
**修复方案**:
- 在问题2修复时一并处理
- 添加清晰的错误信息

### 11. 【代码质量】权限编码正则被移除
**文件**: `frontend/src/views/system/tenant-permission/index.vue`
**问题**: 删除了 `^[a-z][a-z0-9-]*:[a-z][a-z0-9-]*$` 校验
**修复方案**:
- 恢复前端格式校验，减少无效请求

### 12. 【代码质量】TenantAuthService.GetTenantMenus 未递归子菜单
**文件**: `backend/MinBok/Services/Tenant/TenantAuthService.cs`
**问题**: 只输出扁平 `{name, path, icon}`，未处理子菜单
**修复方案**:
- 递归查询子节点并构造 `children` 结构
- 参考原硬编码版本的结构

---

## 修复顺序建议

1 → 2 → 3 → 6 → 4 → 7 → 5 → 8 → 12 → 11 → 9 → 10

---

## 验证要求

修复完成后需要：
1. 编译后端代码确认无语法错误
2. 检查 EF migration 是否需要新增
3. 更新 change_logs 记录本次修复
