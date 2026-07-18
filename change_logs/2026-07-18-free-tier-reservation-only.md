# 重新定义免费版 - 仅预约功能

## 背景

原免费版与付费版功能边界不清晰，新建免费版租户时所有功能开关都按默认值（排班/报表默认开启）。用户期望：免费版是极简预约工具，只有预约功能（C 端客人自助预约 + 商家后台代客预约），审批通过后占用时间槽，无员工管理、无排班管理。

## 变更范围

| 模块 | 文件 | 改动 |
|------|------|------|
| 后端 | `Services/System/TenantService.cs` | 新增 `ApplyPackageDefaults`，按 PackageId 应用默认配置 |
| 后端 | `Services/Tenant/TenantAuthService.cs` | 员工/排班菜单加 `HasSchedule` 检查 |
| 后端 | `Services/Biz/ReservationService.cs` | Confirm 不强制选员工，加门店级别冲突检测；CheckConflict 状态范围调整 |

## 详细改动

### 1. 后端 - 套餐默认配置

**文件:** `backend/MinBok/Services/System/TenantService.cs`

新增私有方法 `ApplyPackageDefaults`，在 `Create` 中创建租户后调用：

```csharp
private static void ApplyPackageDefaults(Models.Tenant tenant)
{
    if (tenant.PackageId == 0) // 免费版
    {
        tenant.HasSchedule = false;
        tenant.HasMember = false;
        tenant.HasCard = false;
        tenant.HasMarketing = false;
        tenant.HasReport = false;
        tenant.HasMultiStore = false;
        tenant.StaffLimit = 0;
        tenant.StoreLimit = 1;
        tenant.MonthOrderLimit = 0;
        tenant.SmsBalance = 0;
    }
    else // 付费版
    {
        tenant.HasSchedule = true;
        tenant.HasReport = true;
        tenant.StaffLimit = 10;
        tenant.StoreLimit = 1;
    }
}
```

**套餐对照表**：

| 字段 | 免费版 (PackageId=0) | 付费版 |
|------|------|------|
| HasSchedule（排班） | false | true |
| HasMember（会员） | false | false |
| HasCard（会员卡） | false | false |
| HasMarketing（营销） | false | false |
| HasReport（报表） | false | true |
| HasMultiStore（多门店） | false | false |
| StaffLimit（员工上限） | 0 | 10 |
| StoreLimit（门店上限） | 1 | 1 |
| MonthOrderLimit（月订单上限） | 0（不限） | 0（不限） |
| SmsBalance（短信余额） | 0 | 0 |

**说明:** 已存在的免费版租户不回填，保持原配置；管理员可通过编辑对话框手动调整。

### 2. 后端 - 菜单生成

**文件:** `backend/MinBok/Services/Tenant/TenantAuthService.cs`

`GetTenantMenus` 中员工/排班菜单的显示增加 `tenant.HasSchedule` 检查：

```csharp
if (tenant.HasSchedule && HasPerm("staff:view"))
    serviceChildren.Add(new { name = "员工管理", path = "/tenant/services/staff", icon = "User" });
if (tenant.HasSchedule && HasPerm("schedule:view"))
    serviceChildren.Add(new { name = "排班管理", path = "/tenant/services/schedule", icon = "Calendar" });
```

`hasServiceMenu` 判断也加上 `HasSchedule` 前置：

```csharp
bool hasServiceMenu = HasPerm("category:view") || HasPerm("service:view") || (tenant.HasSchedule && HasPerm("staff:view"));
```

免费版租户登录后，菜单只显示：首页 / 门店管理 / 服务管理（仅分类+项目） / 预约管理 / 客户管理。

### 3. 后端 - 预约审批逻辑

**文件:** `backend/MinBok/Services/Biz/ReservationService.cs`

#### Confirm 方法改动

**之前:** 强制要求为所有项目选择员工，仅基于员工做冲突检测。

**现在:**

```csharp
// Validate staff (only if specified - free tier tenants have no staff management)
if (confirmItem.StaffId.HasValue)
{
    var staffExists = await _db.Staff.AnyAsync(...);
    if (!staffExists)
        return ApiResponse.Error("员工不存在或已禁用", 400);
}
```

不强制选员工，免费版租户的预约 `StaffId` 可以留空。

#### 冲突检测改动

**之前:** 只检测员工冲突，状态范围 `>=0 && <=2`（Pending/Confirmed/Arrived），意味着 Pending 也算占用时间。

**现在:** 双层检测

1. **员工冲突**（指定了员工时）：同员工同时段不能有 Confirmed/Arrived 预约
2. **门店冲突**（必检）：同门店同时段不能有 Confirmed/Arrived 预约

状态范围改为 `i.Status == 1 || i.Status == 2`，**Pending 不算占用时间**（符合"审批通过才占用"语义）。

```csharp
// 基于门店冲突检测（同门店同时段不能有两个审批通过的预约）
var storeOverlap = await _db.ReservationItems
    .Where(i => i.TenantId == tenantId
        && i.Id != confirmItem.ItemId
        && (i.Status == 1 || i.Status == 2) // Confirmed/Arrived 才占用时间
        && i.StartTime.CompareTo(endStr) < 0
        && endStr.CompareTo(i.StartTime) > 0)
    .Join(_db.Reservations, ...)
    .Where(j => j.r.AppointmentDate.Date == reservation.AppointmentDate.Date
        && j.r.StoreId == reservation.StoreId)
    .AnyAsync();

if (storeOverlap)
    return ApiResponse.Error("该时间段门店已有其他审批通过的预约，请调整时间", 400);
```

#### CheckConflict 改动（Create 时预检）

状态范围同步改为 `i.Status == 1 || i.Status == 2`，只检测 Confirmed/Arrived。Pending 不算占用，避免创建多个待审批预约时互相阻塞。

## 免费版预约流程

1. **C 端客人预约**（或商家后台代客预约）：
   - 选择门店、服务项目、客户姓名电话、时间
   - 不需要选员工（免费版无员工概念）
   - 创建为 Pending 状态，不占用时间
2. **商家审批**：
   - 在预约管理列表点"确认"
   - 后端检测门店时间冲突（同门店同时段不能有其他 Confirmed/Arrived 预约）
   - 通过则改为 Confirmed 状态，占用时间槽
3. **客户上门/完成**：
   - 商家标记"已上门" -> Arrived
   - 商家标记"已完成" -> Completed
4. **取消**：
   - 任何状态（除已完成）可取消，释放时间槽

## 验证

- `cd backend/MinBok && dotnet build` - 后端编译通过

## 注意事项

- 免费版租户看不到"员工管理"和"排班管理"菜单，但仍可创建预约（无员工字段）
- 付费版租户仍然可以指定员工，员工冲突 + 门店冲突双层检测
- 已存在的免费版租户不会被强制改配置，需管理员手动通过编辑调整
- 前端审批对话框如果强制要求选员工，需相应改造（本次未改前端，待验证后再处理）
