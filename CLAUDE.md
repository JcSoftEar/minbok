# MinBok 项目结构

## 前端项目

### 目录与端口

| 目录 | 项目 | 端口 | 使用者 | 说明 |
|------|------|------|--------|------|
| `frontend/` | **商户平台** | **7100** | 平台管理员 | 管理后台（系统管理、用户角色、租户管理、日志等） |
| `frontend-tenant/` | **租户平台** | **7200** | 租户商家 | 商家端（门店管理、服务配置、员工管理等） |
| `backend/MinBok/` | API | 7300 | — | 后端接口 |

### 路由划分

**商户平台 `frontend/`（port 7100）** — 平台管理员使用
- `/dashboard` — 首页
- `/system/users` — 用户管理
- `/system/roles` — 角色管理
- `/system/permissions` — 权限管理
- `/system/settings` — 系统设置
- `/system/tenants` — 租户管理
- `/system/tenant-users` — 租户用户管理
- `/system/stores` — 门店管理
- `/system/packages` — 套餐管理
- `/logs/operation` — 操作日志
- `/logs/exception` — 异常日志
- `/profile` — 个人中心
- 登录: 平台登录（admin login）

**租户平台 `frontend-tenant/`（port 7200）** — 租户商家使用
- `/dashboard` — 首页
- `/tenant/stores` — 门店管理
- `/tenant/services/categories` — 服务分类
- `/tenant/services/items` — 服务项目
- `/tenant/services/staff` — 员工管理
- `/tenant/users` — 用户管理
- `/tenant/roles` — 角色管理
- `/tenant/settings` — 设置
- `/profile` — 个人中心
- 登录: 商家登录（tenant-login）
