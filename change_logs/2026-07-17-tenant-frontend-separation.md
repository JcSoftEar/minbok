# 租户平台独立为单独前端项目

## 背景
租户平台和商户平台之前混在同一个 `frontend/` 项目里，路由和代码耦合在一起。现在拆成两个独立前端项目，方便分别开发和部署。

## 改动

### 新建项目 `frontend-tenant/`
- 复制 `frontend/` 创建 `frontend-tenant/`
- 修改 `package.json` → name: `minbok-tenant`
- 修改 `vite.config.js` → dev port: 3418
- 修改 `index.html` → title: MinBok 商家端

### 商户平台 `frontend/` — 清理
- 删除 `views/tenant/*`（门店管理、服务分类、服务项目、员工管理、用户管理、角色管理、设置）
- 删除 `api/tenant-roles.js`、`api/tenant-staff.js`
- 重写 `router/index.js` — 移除 tenant/* 路由
- 重写 `stores/auth.js` — 移除 tenantLogin、isTenant、userType、tenantName 相关代码
- 重写 `api/auth.js` — 移除 tenantLogin 导出
- 重写 `views/login/index.vue` — 去掉 tabs，只有平台登录

### 租户平台 `frontend-tenant/` — 清理
- 删除 `views/system/*`、`views/logs/*`
- 删除 `api/users.js`、`roles.js`、`permissions.js`、`tenants.js`、`tenant-users.js`、`packages.js`、`logs.js`
- 删除 `directives/` 目录（不需要 v-permission 指令）
- 保留 `api/config.js`（登录页底部版权信息需要）
- 重写 `router/index.js` — 只有 dashboard + tenant/* + profile 路由
- 重写 `stores/auth.js` — 只有 tenantLogin，固定 userType=tenant
- 重写 `api/auth.js` — 只有 tenantLogin 导出
- 重写 `views/login/index.vue` — 去掉 tabs，只有商家登录，标题改为"商家管理平台"
- 重写 `main.js` — 不注册 v-permission 指令

## 验证
- `frontend/` 构建成功
- `frontend-tenant/` 构建成功
- 两个项目各自独立运行互不干扰
