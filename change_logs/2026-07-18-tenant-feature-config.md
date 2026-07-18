# 租户管理显示并可调整功能配置属性

## 背景

租户模型 `Tenant` 中有多个从套餐复制过来的属性（`StaffLimit`、`StoreLimit`、`HasSchedule` 等），但租户管理界面既不显示也不可调整，管理员只能通过修改套餐影响新租户，无法针对单个租户独立调整。

## 变更范围

| 模块 | 文件 | 改动 |
|------|------|------|
| 后端 | `DTOs/ApiResponse.cs` | `UpdateTenantRequest` 加 10 个功能配置字段 |
| 后端 | `Services/System/TenantService.cs` | `Update` 方法处理这些字段 |
| 商户前端 | `views/system/tenant/index.vue` | 编辑对话框加"功能配置"分区；列表加"功能"列和"上限"列 |

## 涉及字段

### 数值类
- `StaffLimit` - 员工上限
- `StoreLimit` - 门店上限
- `MonthOrderLimit` - 月订单上限
- `SmsBalance` - 短信余额

### 开关类
- `HasSchedule` - 排班
- `HasMember` - 会员
- `HasCard` - 会员卡
- `HasMarketing` - 营销
- `HasReport` - 报表
- `HasMultiStore` - 多门店

## 详细改动

### 1. 后端 DTO 扩展

**文件:** `backend/MinBok/DTOs/ApiResponse.cs`

`UpdateTenantRequest` 加 10 个 nullable 字段（int? / bool?），仅在传入时更新对应字段，未传保持原值。这样"套餐"对话框只传 `packageId + packageExpireTime` 时不会误改其他字段。

### 2. 后端 Update 方法

**文件:** `backend/MinBok/Services/System/TenantService.cs`

```csharp
// 功能配置（从套餐复制，可独立调整）
if (request.StaffLimit.HasValue)
    tenant.StaffLimit = request.StaffLimit.Value;
// ... 其余字段同理
```

### 3. 前端编辑对话框

**文件:** `frontend/src/views/system/tenant/index.vue`

新增"功能配置"分区（el-divider 分隔），位于"状态"字段后：

- **员工上限** - `el-input-number` 0~99999
- **门店上限** - `el-input-number` 1~999
- **月订单上限** - `el-input-number` 0~999999（0 表示不限）
- **短信余额** - `el-input-number` 0~999999
- **功能开关** - 6 个 `el-checkbox`（排班/会员/会员卡/营销/报表/多门店）

### 4. 前端列表新增列

| 列 | 内容 |
|------|------|
| 功能 | 用 tag 展示启用的功能（排班/会员/会员卡/营销/报表/多门店） |
| 上限 | 用三行小字展示员工、门店、月订单上限 |

### 5. 表单状态与处理

- `form` 加 10 个新字段，默认值：员工 10、门店 1、月订单 0（不限）、短信 0、排班开启、报表开启、其他关闭
- `openCreate` 重置为默认值
- `openEdit` 从行数据读取并转换
- `handleSubmit` 编辑模式提交所有功能配置字段

## 验证

- `cd backend/MinBok && dotnet build` - 后端编译通过
- `cd frontend && npm run build` - 前端构建通过（589ms）

## 使用流程

1. 商户平台 -> 系统管理 -> 租户管理
2. 列表中可以看到每个租户启用的功能 tag 和上限值
3. 点击"编辑"按钮，弹窗底部新增"功能配置"分区
4. 调整员工上限/门店上限/月订单上限/短信余额，或勾选/取消功能开关
5. 点击"确认"保存

## 注意事项

- 字段都是 nullable，"套餐"对话框只传 `packageId + packageExpireTime` 时不会误改其他字段
- 新建租户时仍按默认值创建（员工 10、门店 1、排班+报表开启），创建后可通过编辑调整
- "套餐"对话框（`openPackageEdit` / `handlePackageSubmit`）逻辑不变，只改套餐字段
