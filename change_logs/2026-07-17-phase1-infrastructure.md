# 阶段一：基础设施层完成

## 概述
完成 MinBok SaaS 预约系统的基础设施层开发，包括雪花ID生成器、多租户基础设施、套餐权限体系、Redis 服务封装及单元测试。

## 新增文件

### Common/
- **SnowflakeIdGenerator.cs** — 雪花ID生成器（Twitter Snowflake 标准实现，epoch 2025-01-01，10位 worker ID，12位序列号，线程安全）
- **ISnowflakeEntity.cs** — 雪花ID实体接口
- **IMultiTenantEntity.cs** — 多租户实体接口（TenantId 属性约束）
- **TenantContext.cs** — 请求级租户上下文（Scoped 服务）
- **PackageLevel.cs** — 套餐级别枚举（Free/Basic/Standard/Business/Enterprise）

### Attributes/
- **PackagePermissionAttribute.cs** — 套餐权限特性，标记在 Controller/Action 上

### Middleware/
- **TenantMiddleware.cs** — 租户提取中间件（JWT Claim 优先，X-Tenant-Id  Header 备选）
- **PackagePermissionFilter.cs** — 套餐权限授权过滤器（检查当前租户套餐级别是否满足特性要求）

### Services/
- **RedisService.cs** — Redis 服务封装（单例，基于 StackExchange.Redis，支持基础 CRUD、分布式锁、SetNx、自增）

### Tests/
- **MinBok.Tests/** — xUnit 测试项目
  - **SnowflakeIdGeneratorTests.cs** — 8 个测试用例（递增、去重、并发、参数校验、worker ID 提取）
  - **TenantContextTests.cs** — 6 个测试用例（默认状态、设置/读取、异常）
  - **PackagePermissionTests.cs** — 9 个测试用例（特性应用、过滤器逻辑、权限判定、继承）

## 修改文件

- **MinBok.csproj** — 添加 StackExchange.Redis 包引用
- **appsettings.json** — 新增 Redis、WeChat、Sms、Oss 配置节
- **Program.cs** — 注册 SnowflakeIdGenerator（Singleton）、TenantContext（Scoped）、RedisService（Singleton）、TenantMiddleware、PackagePermissionFilter
- **AppDbContext.cs** — 新增构造函数 DI、SaveChangesAsync 雪花ID自动赋值、ApplyMultiTenantFilters 多租户查询过滤器

## 迁移文件
- **Migrations/20260717040400_Phase1Infrastructure.cs** — 模型变更迁移（int→long 主键/外键适应雪花ID，MySQL 类型优化 TEXT→varchar）

## 测试结果
23/23 全部通过，主项目编译 0 警告 0 错误。

## 待办
- Phase 2：租户管理模块（Tenant CRUD、TenantUser 表、租户套餐管理）
- PackagePermissionFilter 中的 TODO（从 TenantService 解析租户实际套餐级别）
