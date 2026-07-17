# 全项目重命名：ZJAdmin/最简后台 → MinBok

## 概述
将项目从"最简后台（ZJAdmin）"全面重命名为"MinBok"，涉及代码命名空间、目录结构、项目文件、UI 文本、数据库种子数据、文档等全范围。

## 修改内容

### 目录与文件重命名
- `backend/ZJAdmin.Api/` → `backend/MinBok/`
- `ZJAdmin.Api.csproj` → `MinBok.csproj`
- `ZJAdmin.Api.http` → `MinBok.http`
- `最简后台.sln` → `MinBok.sln`
- `最简后台(zjadmin)产品需求文档(PRD).md` → `MinBok产品需求文档(PRD).md`

### 后端代码（C#）
- 命名空间 `ZJAdmin.Api` → `MinBok`（所有 .cs 文件）
- 种子数据：site_title/keywords/copyright 中的 "ZJAdmin 最简后台" → "MinBok"
- Swagger 标题：`ZJAdmin API` → `MinBok API`
- JWT 配置：Issuer/Audience 从 `ZJAdmin` → `MinBok`
- EF Core 迁移文件中的种子数据同步更新

### 前端代码
- UI 标题文字："ZJAdmin 最简后台" → "MinBok"
- Index.html 标题更新
- env 文件标题更新
- GitHub 链接更新

### 部署配置
- Docker Compose：image/container/volume 名称更新
- Jenkinsfile：image/container 名称、Git 仓库 URL 更新
- 环境配置文件中的连接字符串同步调整
