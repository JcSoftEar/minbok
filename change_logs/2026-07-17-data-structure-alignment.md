# 数据结构文档调整：对齐现有 MinBok 底座 + 决策落地

## 修改内容
- **数据结构文档**：全面重写，对齐用户决策
- **工程结构文档**：补充 `sys_tenant_user` 相关 Controller/Service/Model

## 关键调整

### `sys_user` 处理
保留现有 MinBok 的 `sys_user`（平台管理员 RBAC），新增 `sys_tenant_user` 表用于 SaaS 商家员工账号体系，两套物理隔离。

### 新增现有平台底座表章节
在文档开篇列出 8 张现有 MinBok 系统表（`sys_user`/`sys_role`/`sys_permission`/`sys_user_role`/`sys_role_permission`/`sys_operation_log`/`sys_exception_log`/`sys_config`），说明直接复用、结构不变。

### ID 策略
全部新建表使用雪花ID，现有表标注迁移说明。

### 技术栈修正
SqlSugar → EF Core 8，多租户方案修正为 EF Core Global Query Filter。

### 表前缀约定
`sys_` = 平台底座 + SaaS 系统表，`biz_` = SaaS 业务表。
