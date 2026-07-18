# 创建业务数据时按租户配置校验

## 背景

新增门店/员工/排班/预约时，没有根据租户的套餐配置（StoreLimit/StaffLimit/HasSchedule/MonthOrderLimit）进行校验。例如：
- 免费版（无排班）可以创建员工和排班
- 门店数量超上限不拦截
- 员工数量用的是 `package.MaxStaff` 而非 `tenant.StaffLimit`
- 月预约数无上限检查

需要统一在所有"创建"操作入口加上租户配置校验。

## 改动清单

| 业务 | 文件 | 应检查的配置 | 改动 |
|------|------|------|------|
| 新增门店 | `Controllers/Tenant/TenantStoreController.cs` | `StoreLimit` | 新增门店数检查 |
| 新增门店（平台侧） | `Services/System/StoreService.cs` | `StoreLimit` | 新增门店数检查 |
| 新增员工 | `Services/Biz/StaffService.cs` | `HasSchedule` + `StaffLimit` | 改用 `tenant.StaffLimit` + 新增 `HasSchedule` 检查 |
| 新增排班 | `Services/Biz/ScheduleService.cs` | `HasSchedule` | 新增 `HasSchedule` 检查 |
| 新增预约 | `Services/Biz/ReservationService.cs` | `MonthOrderLimit` | 新增月预约数检查 |

## 详细改动

### 1. 门店新增 - 双入口都加 `StoreLimit` 检查

**租户侧** `TenantStoreController.Create`：

```csharp
var tenant = await _db.Tenants.FindAsync(tenantId);
if (tenant == null)
    return ApiResponse.Error("租户不存在", 400);

if (tenant.StoreLimit > 0)
{
    var currentCount = await _db.Stores.CountAsync(s => s.TenantId == tenantId);
    if (currentCount >= tenant.StoreLimit)
        return ApiResponse.Error($"门店数量已达上限（{tenant.StoreLimit}个），请升级套餐或调整上限", 400);
}
```

**平台侧** `StoreService.Create`：同样加上述校验，避免平台管理员绕过限制。

### 2. 员工新增 - 改用 `tenant.StaffLimit` + `HasSchedule` 检查

**文件:** `Services/Biz/StaffService.cs`

**之前:** 检查 `package.MaxStaff`（错误的来源）

**现在:**

```csharp
var tenant = await _db.Tenants.FindAsync(tenantId);
if (tenant == null)
    return ApiResponse.Error("租户不存在", 400);

// 免费版无员工管理功能
if (!tenant.HasSchedule)
    return ApiResponse.Error("当前套餐不支持员工管理功能", 403);

// Check staff limit (0 = unlimited)
if (tenant.StaffLimit > 0)
{
    var currentCount = await _db.Staff.CountAsync(s => s.TenantId == tenantId);
    if (currentCount >= tenant.StaffLimit)
        return ApiResponse.Error($"员工数量已达上限（{tenant.StaffLimit}个）", 400);
}
```

### 3. 排班新增 - 加 `HasSchedule` 检查

**文件:** `Services/Biz/ScheduleService.cs`

```csharp
var tenant = await _db.Tenants.FindAsync(tenantId);
if (tenant == null)
    return ApiResponse.Error("租户不存在", 400);

// 免费版无排班管理功能
if (!tenant.HasSchedule)
    return ApiResponse.Error("当前套餐不支持排班管理功能", 403);
```

### 4. 预约新增 - 加 `MonthOrderLimit` 检查

**文件:** `Services/Biz/ReservationService.cs`

在 `Create` 方法开头加：

```csharp
// Check tenant monthly order limit
var tenant = await _db.Tenants.FindAsync(tenantId);
if (tenant == null)
    return ApiResponse.Error("租户不存在", 400);

if (tenant.MonthOrderLimit > 0)
{
    var now = DateTime.UtcNow;
    var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
    var monthEnd = monthStart.AddMonths(1);
    var monthOrderCount = await _db.Reservations
        .CountAsync(r => r.TenantId == tenantId
            && r.CreateTime >= monthStart
            && r.CreateTime < monthEnd);
    if (monthOrderCount >= tenant.MonthOrderLimit)
        return ApiResponse.Error($"本月预约数已达上限（{tenant.MonthOrderLimit}个）", 400);
}
```

**说明:**
- 用 UTC 时间（与 CreateTime 存储一致）
- `0 = 不限`
- 按创建时间（不是预约日期）统计，避免修改预约日期导致跨月漏洞

## 校验规则对照

| 字段 | 类型 | 0 含义 | 检查逻辑 |
|------|------|------|------|
| `StoreLimit` | int | 不限 | 当前门店数 >= 上限时拒绝 |
| `StaffLimit` | int | 不限 | 当前员工数 >= 上限时拒绝 |
| `MonthOrderLimit` | int | 不限 | 当月预约数 >= 上限时拒绝 |
| `HasSchedule` | bool | - | false 时拒绝创建员工/排班 |

## 验证

- 后端编译通过（仅因 `MinBok.exe` 被运行进程锁定，文件复制失败；C# 代码无 CS 编译错误）
- 用户重启 API 后即可生效

## 注意事项

- 门店/员工/排班的 Update 操作不加这些校验（编辑不应受限于上限）
- 门店/员工/排班删除不受影响
- 预约的 Confirm/Cancel/Complete 等状态变更也不加 `MonthOrderLimit` 检查（创建时已拦截）
- 服务项目新增的 `MaxServices` 检查之前已实现，本次未改动
