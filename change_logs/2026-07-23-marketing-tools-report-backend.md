# 营销工具后端 + 数据报表后端补完

## 变更内容

### 一、营销工具后端

#### 1.1 优惠券管理（Coupon）
- **新增模型** `UserCoupon`（`biz_user_coupon`）— 客户领取的优惠券记录，含领用时间、使用时间、状态、关联预约ID
- **Coupon 模型新增字段** `LimitPerUser`（每人限领）
- **CouponService 新增方法**：
  - `GetAvailableCoupons(customerId)` — C端可领取优惠券列表
  - `ClaimCoupon(couponId, customerId)` — C端领取优惠券，含每人限领校验
  - `GetMyCoupons(customerId, status)` — C端我的优惠券列表
  - `UseCoupon(userCouponId, reservationId)` — 核销优惠券

#### 1.2 营销活动管理（Activity）
- **新增模型** `ActivityServiceItem`（`biz_activity_service_item`）— 活动与服务项目关联表
- **ActivityService 新增方法**：
  - `ToggleStatus(id)` — 启用/禁用/结束活动（状态流转：draft→active→ended→active）
  - `LinkServiceItems(id, serviceItemIds)` — 关联服务项目（先删后增）
  - `GetLinkedServiceItems(id)` — 获取已关联服务项目
  - `GetAvailableActivities()` — C端当前可用活动列表

#### 1.3 储值卡/次卡（Card）
- 已有完整 CRUD + 充值/消费/退款逻辑，无需额外修改

### 二、数据报表后端

#### 2.1 营收统计
- `GetRevenueSummary()` — 今日/本周/本月/本年营收汇总 + 环比
- `GetRevenueByService(query)` — 收入来源分析（服务项目维度）
- `GetRevenueTrendByGroup(query)` — 按日/月聚合趋势

#### 2.2 预约统计
- `GetAppointmentStats()` — 今日预约数/待确认/已完成/已取消
- `GetAppointmentTrend(query)` — 预约趋势图数据
- `GetHotServices(query)` — 热门服务项目 TOP10

#### 2.3 客户分析
- `GetCustomerRanking(query)` — 客户消费排行 TOP20
- `GetNewCustomerTrend(query)` — 新增客户趋势

### 三、C端新增接口

| 方法 | 路由 | 说明 |
|------|------|------|
| GET | `/api/v1/client/coupons/available` | 可领取优惠券列表（匿名可访问） |
| POST | `/api/v1/client/coupons/{id}/claim` | 领取优惠券 |
| GET | `/api/v1/client/coupons/mine` | 我的优惠券列表 |
| GET | `/api/v1/client/activities/available` | 当前可用活动（匿名可访问） |

### 四、数据库变更
- **新增表**：`biz_user_coupon`（客户优惠券领取记录）
- **新增表**：`biz_activity_service_item`（活动-服务项目关联）
- **新增字段**：`biz_coupon.LimitPerUser`（每人限领数量）
- 迁移：`AddMarketingEnhancements`

### 五、新增/修改文件清单

| 文件 | 操作 |
|------|------|
| `backend/MinBok/Models/UserCoupon.cs` | 新增 |
| `backend/MinBok/Models/ActivityServiceItem.cs` | 新增 |
| `backend/MinBok/Models/Coupon.cs` | 修改：+LimitPerUser |
| `backend/MinBok/DTOs/ApiResponse.cs` | 修改：+LimitPerUser, +LinkServiceItemsRequest |
| `backend/MinBok/Data/AppDbContext.cs` | 修改：+UserCoupons, +ActivityServiceItems, +indexes |
| `backend/MinBok/Services/Biz/CouponService.cs` | 修改：+GetAvailableCoupons, +ClaimCoupon, +GetMyCoupons, +UseCoupon |
| `backend/MinBok/Services/Biz/ActivityService.cs` | 修改：+ToggleStatus, +LinkServiceItems, +GetLinkedServiceItems, +GetAvailableActivities |
| `backend/MinBok/Services/Biz/ReportService.cs` | 修改：+GetRevenueSummary, +GetRevenueByService, +GetAppointmentStats, +GetAppointmentTrend, +GetHotServices, +GetCustomerRanking, +GetNewCustomerTrend |
| `backend/MinBok/Controllers/Biz/ActivityController.cs` | 修改：+ToggleStatus, +LinkServiceItems, +GetLinkedServiceItems |
| `backend/MinBok/Controllers/Biz/ReportController.cs` | 修改：+7个新报表端点 |
| `backend/MinBok/Controllers/Client/ClientCouponController.cs` | 新增 |
| `backend/MinBok/Controllers/Client/ClientActivityController.cs` | 新增 |
| `backend/MinBok/Migrations/20260722185850_AddMarketingEnhancements.cs` | 新增 |
| `backend/MinBok/Migrations/20260722185850_AddMarketingEnhancements.Designer.cs` | 新增 |

### 六、验证结果
- `dotnet build` — **0 errors, 0 new warnings**
- EF Core 迁移已生成（`AddMarketingEnhancements`）