# OpenCode审查问题修复任务

## 任务概述
修复OpenCode代码审查+安全审计发现的16个问题，优先级从高到低。

---

## 🔴 严重问题（必须修复）

### 1. 路由占位符损坏，延期功能根本不可用
**文件**: `frontend-tenant/src/api/reservations.js:27-29`
**问题**: `postponeReservation(id, data)` 的 `id` 参数被丢弃，URL变成字面量
**修复**: 确保URL格式为 `` `/api/v1/tenant/reservations/${id}/postpone` ``

### 2. `currentReservationId` 未在延期时赋值
**文件**: `frontend-tenant/src/views/tenant/reservation/index.vue`
**问题**: `openPostpone()` 不设置 `currentReservationId`，`handlePostpone` 用的是陈旧ID
**修复**: 在 `openPostpone` 中添加 `currentReservationId.value = row.id`，或改用 `detailData.value.id`

### 3. `Number(null)` 转为 0
**文件**: `frontend-tenant/src/views/tenant/reservation/index.vue`
**问题**: `staffId: Number(item.staffId)` 当未选员工时变成 `0`
**修复**: 改为 `staffId: item.staffId === '__random__' || item.staffId === null ? null : Number(item.staffId)`
**注意**: 检查所有 `Number(item.staffId)` 出现的地方，统一修复

### 4. 空items确认导致双重预订
**文件**: `backend/MinBok/Services/Biz/ReservationService.cs` Confirm方法
**问题**: `handleDetailConfirm` 发送 `{ items: [] }`，后端确认但不更新item.Status
**修复方案**:
- 方案A（推荐）：后端Confirm方法，当items为空时，自动获取该预约所有items并设置默认时间
- 方案B：后端Reject空items列表，返回错误

---

## 🟠 高危问题

### 5. TOCTOU竞态 — 无事务/锁
**文件**: `backend/MinBok/Services/Biz/ReservationService.cs` Postpone方法
**问题**: 冲突检测与SaveChanges之间无隔离
**修复**: 使用 `BeginTransactionAsync` 包裹整个Postpone操作

### 6. 时间字符串未规范化
**文件**: `backend/MinBok/Services/Biz/ReservationService.cs:391,401,449`
**问题**: `TimeOnly.TryParse` 后直接用原始字符串比较和存储
**修复**: 统一 `var startStr = start.ToString("HH:mm")` 后再比较和存储

### 7. 兄弟项目不互查冲突
**文件**: `backend/MinBok/Services/Biz/ReservationService.cs` Postpone方法
**问题**: 同一预约的A、B两项目可改到重叠时段
**修复**: 在循环内维护一个已处理项目的内存列表，检测时排除同ReservationId的在途变更

### 8. 服务端允许延期到过去日期
**文件**: `backend/MinBok/Services/Biz/ReservationService.cs:380`
**问题**: 无 `newDate >= 今天` 校验
**修复**: 添加 `if (newDate < ChinaTime.Today) return ApiResponse.Error("不能延期到过去日期", 400)`

### 9. 查询未遵循租户过滤
**文件**: `backend/MinBok/Services/Biz/ReservationService.cs:395`
**问题**: `FindAsync(item.ServiceItemId)` 无TenantId
**修复**: 改为 `_db.ServiceItems.FirstOrDefaultAsync(s => s.Id == item.ServiceItemId && s.TenantId == tenantId)`

---

## 🟡 中危问题

### 10. N+1查询优化
**文件**: `backend/MinBok/Services/Biz/ReservationService.cs` Postpone方法
**问题**: 每个item约5次查询
**修复**: 批量预加载ServiceItems，减少查询次数

### 11. 前端无客户端校验
**文件**: `frontend-tenant/src/views/tenant/reservation/index.vue` postponeFormRules
**问题**: 空startTime可提交
**修复**: 在postponeFormRules中添加items的startTime校验

### 12. 小程序时段容量校验
**文件**: `minbok-miniapp/src/pages/public/book.vue`
**问题**: 移除了"区间长度不足则标灰"逻辑
**修复**: 恢复或在后端添加校验（start~end需落在营业时段内）

---

## 🟢 低危问题

### 13. 死代码清理
**文件**: `frontend-tenant/src/views/tenant/reservation/index.vue`
**问题**: `list.value = [...list.value]` 是no-op
**修复**: 删除这行

### 14. 双重报错提示
**文件**: `frontend-tenant/src/views/tenant/reservation/index.vue` catch块
**问题**: 拦截器已弹错，catch又ElMessage.error
**修复**: catch块留空或只做状态重置

---

## 修复顺序
1. 先修复前端严重问题（#1, #2, #3）
2. 再修复后端严重问题（#4）
3. 然后修复高危问题（#5-#9）
4. 最后修复中低危问题

## 验证要求
- 修复后 `dotnet build` 编译通过
- 前端无语法错误
- 所有改动 git commit
