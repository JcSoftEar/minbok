# 预约管理模块 — Phase 4

## 新增功能

### 后端

1. **Customer 客户模型**
   - 独立客户表，挂载在租户下，支持多店共享
   - 字段：Name, Phone, Remark
   - API：`/api/v1/tenant/customers`（租户隔离 CRUD）

2. **Reservation 预约模型**
   - 状态机：0=待确认 → 1=已确认 → 2=已上门 → 3=已完成 / 4=已取消
   - 支持多服务项目（ReservationItem），每个项目独立分配员工和开始时间
   - 自动计算总时长和总金额

3. **预约 API**
   - `GET /api/v1/tenant/reservations` — 分页查询（门店/客户手机/状态/日期范围）
   - `POST /api/v1/tenant/reservations` — 创建预约（含时间格式校验和冲突检测）
   - `PUT /api/v1/tenant/reservations/{id}/confirm` — 确认（分配员工和时间）
   - `PUT /api/v1/tenant/reservations/{id}/arrive` — 标记已上门
   - `PUT /api/v1/tenant/reservations/{id}/complete` — 完成
   - `PUT /api/v1/tenant/reservations/{id}/cancel` — 取消（需填写原因）
   - `DELETE /api/v1/tenant/reservations/{id}` — 删除

4. **冲突检测**
   - 按员工 + 预约日期 + 时间段检查重叠预约
   - 仅检查状态为待确认/已确认/已上门的预约

### 前端

1. **客户管理页面** — `frontend-tenant/src/views/tenant/customer/`
   - 搜索（姓名/手机号）、新增、编辑、删除
   - 简单 CRUD 列表

2. **预约管理页面** — `frontend-tenant/src/views/tenant/reservation/`
   - 搜索过滤：门店、客户手机、状态、日期范围
   - 状态标签展示（待确认/已确认/已上门/已完成/已取消）
   - 操作按钮按状态显示：待确认→确认弹窗、已确认→已上门、已上门→完成、待确认/已确认/已上门→取消
   - 创建弹窗：多服务项目添加（含开始时间选择）
   - 确认弹窗：每个项目独立选择员工和开始时间
   - 取消弹窗：需填写取消原因
   - 详情弹窗：展示预约信息和项目列表

3. **权限配置**
   - 新增 reservation:* 和 customer:* 权限代码配置

## 涉及文件

| 文件 | 变更 |
|------|------|
| `backend/MinBok/Models/Customer.cs` | 新增 |
| `backend/MinBok/Models/Reservation.cs` | 新增 |
| `backend/MinBok/Models/ReservationItem.cs` | 新增 |
| `backend/MinBok/Services/CustomerService.cs` | 新增 |
| `backend/MinBok/Services/ReservationService.cs` | 新增 |
| `backend/MinBok/Controllers/CustomerController.cs` | 新增 |
| `backend/MinBok/Controllers/ReservationController.cs` | 新增 |
| `backend/MinBok/DTOs/ApiResponse.cs` | 新增 DTOs |
| `backend/MinBok/Data/AppDbContext.cs` | 新增 DbSets + 索引 |
| `backend/MinBok/Program.cs` | 注册服务 |
| `backend/MinBok/Services/TenantAuthService.cs` | 新增菜单入口 |
| `frontend-tenant/src/api/customers.js` | 新增 |
| `frontend-tenant/src/api/reservations.js` | 新增 |
| `frontend-tenant/src/views/tenant/customer/index.vue` | 新增 |
| `frontend-tenant/src/views/tenant/reservation/index.vue` | 新增 |
| `frontend-tenant/src/router/index.js` | 新增路由 |
| `frontend-tenant/src/views/tenant/role/index.vue` | 新增权限代码 |

## 待办（后续阶段）

- 阿里云短信通知（预约确认/提醒）
- 短信模板管理
- 支付接口预留
- 预约日历视图
