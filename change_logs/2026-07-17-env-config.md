# 环境配置文件（开发/测试/生产）

## 概述
将原来混杂在 `appsettings.json` 中的配置拆分为 base + 环境覆盖的规范结构，并补充前端 `.env` 文件。

## 修改/新增文件

### 后端 - appsettings 重构
- **appsettings.json** — 精简为基础配置：仅保留 JWT（Issuer/Audience/Key）、默认 DatabaseProvider=Sqlite、基础 Logging
- **appsettings.Development.json** — 开发环境：SQLite、Debug 日志级别、开启 EF Core SQL 日志
- **appsettings.Staging.json** — 测试环境：MySQL（`minbok_staging` 库）、Information 日志
- **appsettings.Production.json** — 生产环境：MySQL（`minbok` 库）、Warning 日志级别

### 后端 - launchSettings
- **Properties/launchSettings.json** — 新增 `Staging` 启动 profile，对应 `ASPNETCORE_ENVIRONMENT=Staging`

### 前端 - .env 文件
- **.env.development** — 空 `VITE_API_BASE_URL`，走 Vite proxy 到 `localhost:5000`
- **.env.staging** — `VITE_API_BASE_URL=http://192.168.31.107:5000`，直连测试服务器
- **.env.production** — 空 `VITE_API_BASE_URL`，生产环境同域 Nginx 反向代理

### 前端 - package.json
- 新增 `build:staging` 脚本：`vite build --mode staging`

## 环境切换方式

### 后端
```bash
# 开发
dotnet run --environment Development

# 测试
dotnet run --environment Staging

# 生产
ASPNETCORE_ENVIRONMENT=Production dotnet MinBok.Api.dll
```

### 前端
```bash
npm run dev          # 开发模式 → .env.development
npm run build:staging  # 测试构建 → .env.staging
npm run build        # 生产构建 → .env.production
```

## 配置优先级
环境变量 > `appsettings.{env}.json` > `appsettings.json`
