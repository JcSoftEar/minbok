# 会员（Member）+ 会员卡（Card）模块实施方案

**日期**: 2026-07-19
**类型**: 新功能
**影响范围**: 后端 + 前端（租户平台）

## 背景与目标

MinBok 租户平台此前仅有 `Customer`（客户）模块，存储基础信息（Name/Phone/Avatar/Gender/Remark），缺乏积分、余额、等级、消费记录等能力。本次为商务版（PackageId=4）和企业版（PackageId=5）套餐补充**会员体系**，支持：

- 客户 → 会员的转换（保留 Customer 记录，Member 表带 CustomerId 外键）
- **储值卡 + 次卡**两种会员卡形态
- **等级 + 积分**双轨制（积分自动累加，达到阈值自动升级）
- 独立流水表追溯充值/消费/退款/积分调整/发卡赠送/升级赠送
- 预约完成后自动累计积分，触发等级评估

## 数据模型

新增 4 张表（迁移 `20260719080832_AddMemberAndCardSystem`）：

### sys_member（会员主表）
- `CustomerId?` 外键关联 `sys_customer.Id`，散客转会员时填入
- 冗余 `Name/Phone/Avatar/Gender` 字段，避免每次 join
- `Level`（int，对应 `sys_member_level.Sort`，1 起）
- `Points`（当前积分余额，可扣减）
- `TotalPoints`（累计获得积分，不扣减，用于等级判定）
- `TotalRecharge` / `TotalConsume` 累计金额
- `LastConsumeTime` 最近消费时间
- 索引：`(TenantId, Phone)` / `(TenantId, Level)` / `(TenantId, CustomerId)`

### sys_card（会员卡表）
- `CardType` 0=储值卡 1=次卡
- `Balance`（decimal，储值卡余额）
- `RemainCount`（int，次卡剩余次数）
- `InitialBalance?` / `InitialCount?` 发卡快照
- `Discount` 卡专属折扣 0.01-1.00，默认 1.00
- `Status` 0=禁用 1=正常 2=已冻结 3=已作废
- `ExpireTime?` null 表示永久
- 索引：`(TenantId, MemberId)` / `(TenantId, CardNo)` UNIQUE / `(TenantId, Status)`

### sys_member_transaction（流水表）
- `Type` 1=充值 2=消费 3=退款 4=积分调整 5=发卡赠送 6=等级升级赠送
- `CardId?` / `ReservationId?` 可选关联
- `BalanceBefore/After`（储值卡）+ `CountBefore/After`（次卡）
- `OperatorId?` / `OperatorName?` 操作人快照
- 索引：`(TenantId, MemberId, CreateTime)` / `(TenantId, CardId, CreateTime)` / `(TenantId, ReservationId)`

### sys_member_level（等级配置表）
- `Sort`（int，1 为最低，递增）
- `MinPoints` 达到此等级所需的累计积分阈值
- `Discount` 等级折扣默认 1.00
- `GiftPoints` 升级到此等级赠送的积分
- 索引：`(TenantId, Sort)` / `(TenantId, Status)`

## 后端实现

### 服务层（`Services/Biz/`）

| 服务 | 职责 |
|---|---|
| `MemberService` | 会员 CRUD、客户转会员、积分/等级手动调整、流水查询 |
| `CardService` | 卡 CRUD、充值、消费、退款；内部封装 `EvaluateLevelAsync` 自动升级 |
| `MemberTransactionService` | 流水查询（按 MemberId/CardId/ReservationId/Type/时间范围） |
| `MemberLevelService` | 等级配置 CRUD + `GetAll`（前端下拉用） |
| `MemberConsumptionService` | 预约完成 hook，自动累计积分并触发等级评估 |

### 控制器（`Controllers/Biz/`）

| 控制器 | 路由前缀 | 权限 |
|---|---|---|
| `MemberController` | `api/v1/tenant/members` | `member:view/create/edit/delete` |
| `CardController` | `api/v1/tenant/cards` | `card:view/create/edit/delete` |
| `MemberTransactionController` | `api/v1/tenant/member-transactions` | `member:view` |
| `MemberLevelController` | `api/v1/tenant/member-levels` | `member:view/create/edit/delete` |

### ReservationService.Complete 集成

新增 `MemberConsumptionService.OnReservationCompletedAsync(reservation, operatorId, operatorName)` hook：

- 仅当 `Reservation.CustomerId` 关联到 Member 时触发
- 累加 `Member.TotalConsume += TotalPrice`
- 累加 `Member.TotalPoints += (long)TotalPrice`（用于等级判定）
- 累加 `Member.Points += (long)TotalPrice`（可消费积分）
- 写 Type=2 流水（CardId=null，Remark="预约消费自动累计积分"）
- 触发 `EvaluateLevelAsync`，达到更高等级阈值时自动升级并赠送积分（Type=6 流水）
- 散客（无 Member）：仅改 Reservation 状态，不写流水
- **不自动扣卡余额/次数** - 由前端「会员卡消费」页面手动操作（保留人工确认环节）

### 双向同步

- `CustomerService.Update`：Customer 资料更新时，若关联到 Member，同步冗余的 Name/Phone 字段
- `MemberService.Update`：Member 资料更新时，若关联到 Customer，同步 Name/Phone 回写

### DataSeeder 补种

新增 `EnsureDefaultMemberLevelsAsync`，对每个租户补种 4 档默认会员等级（仅当租户无 level 记录时补种，幂等）：

| 等级 | 排序 | 阈值积分 | 折扣 | 升级赠送积分 |
|---|---|---|---|---|
| 普通 | 1 | 0 | 1.00 | 0 |
| 银卡 | 2 | 1000 | 0.95 | 50 |
| 金卡 | 3 | 5000 | 0.90 | 200 |
| 钻石 | 4 | 20000 | 0.85 | 500 |

### 菜单

`TenantAuthService.GetTenantMenus` 在 `feature:member` 后追加 `feature:card` 菜单项：

```csharp
if (HasFeature("feature:card") && HasPerm("card:view"))
    menus.Add(new { name = "会员卡", path = "/tenant/cards", icon = "CreditCard" });
```

### DI 注册

`Program.cs` 新增 5 个 Scoped 服务：
```csharp
builder.Services.AddScoped<MemberLevelService>();
builder.Services.AddScoped<MemberTransactionService>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<CardService>();
builder.Services.AddScoped<MemberConsumptionService>();
```

## 前端实现（租户平台 `frontend-tenant`）

### API 文件（`src/api/`）

- `members.js` - 8 个接口（含 convert-from-customer、adjust-points、adjust-level、transactions）
- `cards.js` - 8 个接口（含 recharge、consume、refund）
- `member-transactions.js` - 1 个接口（流水查询）
- `member-levels.js` - 5 个接口（含 `/all` 全量下拉）

### 路由（`src/router/index.js`）

新增 3 条路由：
- `/tenant/members` - 会员管理
- `/tenant/member-levels` - 会员等级
- `/tenant/cards` - 会员卡

### 视图（`src/views/tenant/`）

**`member/index.vue`** - 会员列表
- 工具栏：新增会员、从客户转会员
- 行操作：详情、调整积分、调整等级、删除
- 详情 Drawer 用 el-tabs 拆 3 tab：
  - 基本信息（el-descriptions 展示完整资料）
  - 会员卡（嵌入卡列表，含余额/次数/折扣/状态/过期时间）
  - 流水记录（独立分页，按类型 Tag 区分颜色）

**`member/level.vue`** - 等级配置
- 表格列：排序、等级名、阈值积分、折扣、升级赠送积分、状态、备注
- 行操作：编辑、删除

**`card/index.vue`** - 会员卡列表
- 工具栏：发卡
- 行操作：充值（仅储值卡）、消费、退款、编辑、删除
- 发卡弹窗按 CardType 切换显示"初始余额"或"初始次数"字段
- 充值/消费/退款弹窗独立，操作前后余额/次数清晰展示

## 关键设计决策

1. **冗余字段 vs join**：Member 冗余 Customer 的 Name/Phone/Avatar/Gender，避免每次列表查询都 join Customer 表，代价是 Customer 资料变更时需要双向同步。
2. **Balance 与 RemainCount 分列**：储值卡和次卡语义清晰，按 CardType 取不同列，避免单一 Value 字段的类型歧义。
3. **TotalPoints 不扣减**：等级判定使用 TotalPoints（累计获得积分，仅退款时回滚），区别于 Points（当前可消费积分，可扣减）。
4. **MemberConsumptionService 封装 hook**：避免 `ReservationService -> CardService -> MemberTransactionService` 与未来回查 Reservation 形成循环依赖。
5. **保留人工消费确认**：Reservation.Complete 仅自动累计积分，不自动扣卡余额/次数，由前台手动操作卡消费。

## 迁移与种子

- 迁移名：`20260719080832_AddMemberAndCardSystem`
- 仅创建 4 张新表 + 索引，**不动 sys_customer 表**
- 启动时 `Program.cs` 的 `db.Database.Migrate()` 自动应用
- `DataSeeder.SeedAsync` 新增 `EnsureDefaultMemberLevelsAsync`，对已有租户幂等补种 4 档等级

## 验证

### 后端
```bash
cd backend/MinBok
dotnet build -p:UseAppHost=false --no-incremental   # 0 错误
dotnet ef migrations add AddMemberAndCardSystem       # 已生成
dotnet ef database update                              # 启动时自动应用
```

### 前端
```bash
cd frontend-tenant
npm run build   # ✓ built in 616ms, 0 错误
```

### 接口测试要点
1. 建档会员 → 发储值卡 → 充值 100 → 校验 Balance=100、流水 Type=1
2. 消费 30 → 校验 Balance=70、Member.Points=30、TotalConsume=30、流水 Type=2
3. 退款 10 → 校验 Balance=80、Points=20、流水 Type=3
4. 手动 AdjustPoints +10 → 流水 Type=4
5. ConvertFromCustomer → 校验冗余字段同步
6. 等级自动升级：累计积分至 5000 → Level=金卡，流水 Type=6 升级赠送
7. ReservationService.Complete 联动：会员预约完成 → Member.TotalConsume 增加、Points 增加、流水 Type=2 写入
8. 散客预约完成 → 不触发任何流水
9. 多租户隔离：跨租户查询返回空
10. 权限校验：未授权套餐（PackageId<4）调用 `/api/v1/tenant/members` 返回 403

## 关键文件清单

### 新建（后端 13 个）
- `backend/MinBok/Models/Member.cs` / `Card.cs` / `MemberTransaction.cs` / `MemberLevel.cs`
- `backend/MinBok/Services/Biz/MemberService.cs` / `CardService.cs` / `MemberTransactionService.cs` / `MemberLevelService.cs` / `MemberConsumptionService.cs`
- `backend/MinBok/Controllers/Biz/MemberController.cs` / `CardController.cs` / `MemberTransactionController.cs` / `MemberLevelController.cs`

### 新建（前端 7 个）
- `frontend-tenant/src/api/members.js` / `cards.js` / `member-transactions.js` / `member-levels.js`
- `frontend-tenant/src/views/tenant/member/index.vue` / `member/level.vue` / `card/index.vue`

### 修改
- `backend/MinBok/Data/AppDbContext.cs` - 注册 4 DbSet + 索引
- `backend/MinBok/DTOs/ApiResponse.cs` - 追加 4 模块 DTO
- `backend/MinBok/Data/DataSeeder.cs` - `EnsureDefaultMemberLevelsAsync`
- `backend/MinBok/Services/Tenant/TenantAuthService.cs` - 补 card 菜单
- `backend/MinBok/Services/Biz/ReservationService.cs` - Complete hook
- `backend/MinBok/Services/Biz/CustomerService.cs` - Update 时同步 Member 冗余字段
- `backend/MinBok/Program.cs` - DI 注册 5 个新 Service
- `frontend-tenant/src/router/index.js` - 追加 3 条路由

## 后续可优化

- 会员头像上传（当前仅 URL 字段）
- 等级配置支持自定义图标和颜色（前端展示）
- 流水表 Type=2 的预约消费记录与卡消费记录的关联查询
- 会员卡批量操作（如批量充值/作废）
- 短信/通知：等级升级时推送通知给会员
