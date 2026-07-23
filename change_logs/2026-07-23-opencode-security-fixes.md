# OpenCode 安全漏洞修复

## 修改文件

### 1. `backend/MinBok/Controllers/Client/ClientActivityController.cs`
- **问题**：`[AllowAnonymous]` 接口缺少租户识别，匿名请求时 `TenantContext.TenantId` 可能为 null
- **修复**：注入 `TenantContext`，在 `GetAvailable()` 中检查 `HasTenant`，未设置时返回 400 "缺少租户标识"

### 2. `backend/MinBok/Controllers/Client/ClientCouponController.cs`
- **问题**：`GetCustomerId()` 从 JWT 获取 `client_id` 后未验证该客户是否属于当前租户
- **修复**：
  - `GetCustomerId()` 改为异步方法，查询 `Customers` 表验证客户存在且 `TenantId` 匹配
  - 客户不存在或不属于当前租户时抛出 `InvalidOperationException`（返回 500）
  - 注入 `AppDbContext` 和 `TenantContext` 用于数据库查询
  - `GetAvailable()` 也增加 `HasTenant` 检查

### 3. `backend/MinBok/Services/Biz/CouponService.cs`
- **问题**：`ClaimCoupon()` 中 `ReceivedCount >= TotalCount` 检查和递增操作非原子性，高并发下可能超发
- **修复**：
  - 使用 `ExecuteUpdateAsync` 原子性递增（WHERE `ReceivedCount < TotalCount`）
  - 用 `IDbContextTransaction` 包裹整个操作
  - 递增成功后才检查每人限领，超限时回滚递减
  - 预检改为 `AsNoTracking()` 避免与新事务冲突

## 验证结果
- `dotnet build`：0 错误，4 警告（均为预存警告，非本次修改引入）