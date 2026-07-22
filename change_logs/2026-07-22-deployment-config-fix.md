# 部署配置修复

## 修改内容

### 1. Dockerfile — 添加租户前端构建
- 新增 `frontend-tenant-build` 阶段，构建 `frontend-tenant/` 租户端
- 平台管理端构建时添加 `--base=/admin/` 参数，使资源路径从 `/admin/` 开始
- Runtime 阶段将两个前端 dist 分别复制到 `/usr/share/nginx/html/admin` 和 `/usr/share/nginx/html`

### 2. nginx.conf — 双前端路由
- `/admin/` → 平台管理端（SPA fallback 到 `/admin/index.html`）
- `/` → 租户端（SPA fallback 到 `/index.html`）
- `/api/` → 后端代理（不变）

### 3. 生产配置 — WeChat 结构修正
`appsettings.json` 中 WeChat 配置改为与代码读取一致的结构：
- `WeChat:MiniApp:AppId`（原为 `WeChat:AppId`）
- `WeChat:MiniApp:AppSecret`
- `WeChat:MiniApp:Templates:BookingSuccess/BookingRemind/BookingCancel`
- 新增 `WeChat:MockEnabled`

### 4. docker-compose.yml — 微信环境变量支持
- 添加 `WeChat__*` 环境变量，支持通过 `.env` 覆盖微信配置

### 5. 新增 `.env.example`
- 包含所有 docker-compose 环境变量模板（数据库、微信小程序、模板消息）

## 验证
- `dotnet build` 0 错误 4 警告（均为预存警告，非本次修改引入）