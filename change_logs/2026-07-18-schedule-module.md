---
name: 排班管理模块
description: Phase 3 最后功能 — 员工排班 CRUD，支持每周重复和指定日期
---

# 2026-07-18 排班管理模块

## 新增内容
- **Model**: `StaffSchedule` (sys_staff_schedule) — 支持每周重复排班和指定日期排班
- **Service**: `ScheduleService` — CRUD + 时间格式校验 + 排重
- **Controller**: `ScheduleController` — `api/v1/tenant/schedules`
- **Migration**: `AddStaffSchedule`
- **Frontend**: 排班管理页面（门店/员工筛选、排班类型选择、时间选择器）
- **权限**: 添加 `schedule:*` 权限到角色管理
- **菜单**: 排班管理入口挂在服务管理下

## 当前状态
- Phase 1-3 全部完成 ✅
- 可进入 Phase 4-7 开发
