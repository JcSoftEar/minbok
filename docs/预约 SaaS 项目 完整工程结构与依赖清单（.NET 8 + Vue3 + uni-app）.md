# 预约SaaS项目 完整工程结构与依赖清单（.NET 8 + Vue3 + uni-app）
基于现有 **MinBok** 后台架构扩展（ASP.NET Core 8 + EF Core + Vue3 + Element Plus），遵循「**单体架构模块化**」原则，不另起炉灶，直接在现有基础上叠加 SaaS 业务模块。

---

## 一、后端 .NET 8 项目（基于现有 MinBok 扩展）

沿用现有 **ASP.NET Core 8 Web API + EF Core 8** 技术栈，在原有 RBAC+日志+配置基础上，新增 SaaS 业务模块，统一部署为一个项目。

### 1. 核心NuGet依赖清单

| 分类 | 依赖包 | 来源 | 核心作用 |
| :--- | :--- | :--- | :--- |
| 框架 | ASP.NET Core 8 | 现有 | Web API、DI、配置、日志 |
| ORM | EF Core 8 + SQLite/MySQL | 现有 | 数据访问、迁移、种子数据 |
| 认证 | Microsoft.AspNetCore.Authentication.JwtBearer | 现有 | JWT 身份认证 |
| 密码 | BCrypt.Net-Next | 现有 | 密码加密 |
| 日志 | Serilog.AspNetCore | 现有 | 结构化日志 |
| 缓存/分布式锁 | **StackExchange.Redis** | **新增** | 热点缓存、预约分布式锁、租户限流 |
| 微信支付 | **SKIT.FlurlHttpClient.Wechat.TenpayV3** | **新增** | 微信支付V3服务商模式 |
| 微信消息 | **Senparc.Weixin.MP** | **新增** | 公众号授权、订阅消息 |
| 短信 | **阿里云 SMS SDK** | **新增** | 预约短信通知 |
| 对象存储 | **阿里云 OSS SDK** | **新增** | 商家图片/文件存储 |
| 文档导出 | MiniExcel | 现有 | 订单/报表导出 |
| Swagger | Swashbuckle.AspNetCore | 现有 | API 文档 |

### 2. 项目目录结构（在现有 MinBok 项目内扩展）

```plain
MinBok.sln
└── backend/MinBok/                    # 现有项目（不改名，直接扩展）
    ├── Controllers/                   # API 控制器
    │   ├── AuthController.cs          # [现有] 认证
    │   ├── UsersController.cs         # [现有] 用户管理
    │   ├── RolesController.cs         # [现有] 角色管理
    │   ├── PermissionsController.cs   # [现有] 权限管理
    │   ├── OperationLogsController.cs # [现有] 操作日志
    │   ├── ExceptionLogsController.cs # [现有] 异常日志
    │   ├── ConfigController.cs        # [现有] 系统配置
    │   ├── TenantController.cs        # [新增] 租户管理（平台方）
    │   ├── TenantUserController.cs    # [新增] 商家员工账号
    │   ├── PackageController.cs       # [新增] 套餐/计费（平台方）
    │   ├── MerchantStoreController.cs # [新增] 商家门店管理
    │   ├── StaffController.cs         # [新增] 员工/技师管理
    │   ├── ScheduleController.cs      # [新增] 排班管理
    │   ├── ServiceController.cs       # [新增] 服务项目管理
    │   ├── ReservationController.cs   # [新增] 预约订单（核心引擎）
    │   ├── MemberController.cs        # [新增] 会员管理
    │   ├── CardController.cs          # [新增] 卡项管理
    │   ├── MarketingController.cs     # [新增] 营销工具
    │   ├── ReportController.cs        # [新增] 数据报表
    │   └── ClientController.cs        # [新增] C端用户接口
    ├── Services/                      # 业务逻辑层
    │   ├── AuthService.cs             # [现有] 认证服务
    │   ├── UserService.cs             # [现有] 用户服务
    │   ├── RoleService.cs             # [现有] 角色服务
    │   ├── PermissionService.cs       # [现有] 权限服务
    │   ├── LogService.cs              # [现有] 日志服务
    │   ├── ConfigService.cs           # [现有] 配置服务
    │   ├── TenantService.cs           # [新增] 租户管理
    │   ├── TenantUserService.cs       # [新增] 商家员工账号
    │   ├── PackageService.cs          # [新增] 套餐计费
    │   ├── ReservationService.cs      # [新增] 预约引擎核心
    │   ├── StaffService.cs            # [新增] 员工管理
    │   ├── ScheduleService.cs         # [新增] 排班管理
    │   ├── MemberService.cs           # [新增] 会员管理
    │   ├── CardService.cs             # [新增] 卡项管理
    │   ├── MarketingService.cs        # [新增] 营销服务
    │   ├── ReportService.cs           # [新增] 报表统计
    │   ├── WechatService.cs           # [新增] 微信登录/支付/消息封装
    │   ├── SmsService.cs              # [新增] 短信发送
    │   └── OssService.cs              # [新增] 文件上传
    ├── Models/                        # 数据实体
    │   ├── User.cs                    # [现有]
    │   ├── Role.cs                    # [现有]
    │   ├── Permission.cs              # [现有]
    │   ├── ...                        # [现有] 其余系统实体
    │   ├── Tenant.cs                  # [新增] 租户信息
    │   ├── TenantUser.cs             # [新增] 商家员工账号
    │   ├── TenantPackage.cs           # [新增] 租户套餐
    │   ├── Store.cs                   # [新增] 门店
    │   ├── Staff.cs                   # [新增] 员工/技师
    │   ├── Schedule.cs                # [新增] 排班
    │   ├── ServiceItem.cs             # [新增] 服务项目
    │   ├── ServiceResource.cs         # [新增] 服务-资源绑定
    │   ├── Resource.cs                # [新增] 资源（技师/场地/设备）
    │   ├── ReservationOrder.cs        # [新增] 预约订单（核心）
    │   ├── ReservationTimeSlot.cs     # [新增] 预约时段
    │   ├── Member.cs                  # [新增] 会员
    │   ├── MemberCard.cs              # [新增] 会员卡/次卡/储值卡
    │   ├── CardConsumeRecord.cs       # [新增] 卡项核销记录
    │   ├── Coupon.cs                  # [新增] 优惠券
    │   └── Enums/                     # [新增] 公共枚举（订单状态、资源类型等）
    ├── DTOs/                          # 数据传输对象
    │   ├── ApiResponse.cs             # [现有] 统一响应
    │   ├── ...                        # [现有] 其余 DTO
    │   └── Reservation/               # [新增] 预约模块 DTO
    │   └── Store/                     # [新增] 门店模块 DTO
    ├── Data/
    │   ├── AppDbContext.cs             # [现有] DbContext
    │   └── SeedData.cs               # [扩展] 新增业务种子数据
    ├── Middleware/
    │   ├── ExceptionMiddleware.cs      # [现有] 异常处理
    │   ├── OperationLogMiddleware.cs   # [现有] 操作日志
    │   ├── PermissionAuthorizationFilter.cs  # [现有] 权限校验
    │   ├── MultiTenantFilter.cs       # [新增] 租户上下文解析
    │   └── PackagePermissionFilter.cs # [新增] 套餐权限校验
    ├── Attributes/
    │   ├── PermissionAttribute.cs     # [现有] 权限特性
    │   └── PackagePermissionAttribute.cs  # [新增] 套餐权限特性
    ├── Program.cs                     # [扩展] 注册新增的服务
    └── appsettings.json               # [扩展] 新增 Redis/微信/短信配置
```

### 3. 核心开发约定

1. **多租户强制隔离**
   - 所有业务表携带 `TenantId` 字段（类型 `long`）
   - 使用 **EF Core Global Query Filter** 实现全局行级过滤：
     ```csharp
     modelBuilder.Entity<ReservationOrder>()
         .HasQueryFilter(o => o.TenantId == _currentTenantId);
     ```
   - 过滤器值从 `HttpContext` 中解析的租户上下文获取，请求结束自动清除
   - **禁止业务代码手动拼接租户条件**，从框架层面杜绝数据串号

2. **套餐权限控制**
   - 自定义 `[PackagePermission(PackageLevel.Standard)]` 特性，标注接口对应的最低可用套餐
   - `PackagePermissionFilter` 过滤器自动校验当前商家套餐等级，未开通的功能直接拦截
   - 与现有 `[Permission]` 特性兼容，两者叠加使用

3. **预约防超卖**
   - 预约提交接口统一使用 **Redis 分布式锁**，锁 Key 格式：`lock:reserve:{tenantId}:{resourceId}:{slotId}`
   - 加锁后二次校验数据库库存，兜底用数据库唯一索引：
     ```
     UNIQUE INDEX (tenant_id, resource_id, time_slot_id, order_date)
     ```

4. **统一接口规范**
   - 延续现有格式：`{ code: 200, message: "成功", data: {}, total?: 0 }`
   - 异常统一由 `ExceptionMiddleware` 捕获处理

---

## 二、前端 PC 商家管理后台（在现有 MinBok 前端上扩展）

不另建项目，直接在现有 `frontend/` 上叠加商户端和平台端页面，利用已有 RBAC 权限体系做菜单/按钮级控制。

### 1. 新增依赖

```json
{
  "echarts": "^5.5.0",         // 数据报表图表
  "dayjs": "^1.11.11",         // 时间格式化
  "nprogress": "^0.2.0"        // 路由加载进度条
}
```

### 2. 目录结构（在现有 frontend 内扩展）

```plain
frontend/src/
├── api/                           # API 接口
│   ├── auth.js                    # [现有]
│   ├── users.js                   # [现有]
│   ├── roles.js                   # [现有]
│   ├── permissions.js             # [现有]
│   ├── logs.js                    # [现有]
│   ├── config.js                  # [现有]
│   ├── reservation.js             # [新增] 预约管理
│   ├── store.js                   # [新增] 门店/员工
│   ├── member.js                  # [新增] 会员
│   ├── card.js                    # [新增] 卡项
│   ├── marketing.js               # [新增] 营销
│   └── report.js                  # [新增] 报表
├── views/
│   ├── login/                     # [现有]
│   ├── dashboard/                 # [现有]
│   ├── system/                    # [现有] 系统管理（平台方用）
│   ├── logs/                      # [现有] 日志管理
│   ├── profile/                   # [现有] 个人中心
│   ├── tenant/                    # [新增] 租户管理（平台方）
│   ├── reservation/               # [新增] 预约订单
│   ├── schedule/                  # [新增] 排班
│   ├── service/                   # [新增] 服务项目
│   ├── staff/                     # [新增] 员工管理
│   ├── member/                    # [新增] 会员
│   ├── card/                      # [新增] 卡项
│   ├── marketing/                 # [新增] 营销工具
│   └── report/                    # [新增] 报表
├── stores/
│   ├── auth.js                    # [现有]
│   ├── app.js                     # [现有]
│   └── tenant.js                  # [新增] 当前租户/套餐信息
├── components/
│   ├── ScheduleCalendar.vue       # [新增] 排班日历
│   └── PackageLimitTip.vue        # [新增] 套餐限制提示
├── router/
│   └── index.js                   # [扩展] 新增 SaaS 路由
└── utils/
    ├── request.js                 # [现有] 扩展租户标识
    └── auth.js                    # [现有] 扩展套餐权限判断
```

### 3. 关键约定

- **双层权限控制**：路由层用套餐权限守卫，按钮层用自定义指令 `v-package`，功能未开通时显示升级提示
- **租户标识**：Axios 拦截器自动从 store 获取当前租户 ID，附加到请求头/参数
- **行业模板**：商家注册选行业后，自动加载对应默认配置

---

## 三、uni-app 多端小程序（独立项目）

C端预约 + 商家移动端 + 技师端，一套代码三端复用。与现有 MinBok 独立，技术栈不受限。

### 技术栈
- 框架：uni-app + Vue3 + Vite
- UI：uView Plus
- 状态管理：Pinia
- 请求封装：uni-ajax

### 目录结构（新建 `reservation-mini/`）

```plain
reservation-mini/
└── src/
    ├── pages/
    │   ├── customer/               # C端用户
    │   │   ├── index/              # 首页（服务列表）
    │   │   ├── reserve/            # 预约流程
    │   │   ├── order/              # 我的预约
    │   │   └── mine/               # 个人中心
    │   ├── merchant/               # 商家移动端
    │   │   ├── home/               # 数据看板
    │   │   ├── order/              # 订单管理
    │   │   ├── schedule/           # 排班
    │   │   └── member/             # 会员
    │   └── staff/                  # 员工端
    │       ├── schedule/           # 我的排班
    │       ├── order/              # 我的预约单
    │       └── verify/             # 扫码核销
    ├── components/
    │   ├── TimeSlotPicker.vue      # 时段选择器
    │   └── OrderCard.vue           # 订单卡片
    ├── api/                        # 接口层
    ├── store/                      # Pinia 状态
    └── utils/                      # 工具函数
```

### 角色路由分发
登录后根据角色自动跳转对应首页，路由守卫拦截越权访问。

---

## 四、MVP 阶段开发优先级

| 阶段 | 内容 | 涉及的档位 |
| :--- | :--- | :--- |
| **第一优先级** | 多租户体系 + 预约核心引擎 + C端预约小程序 + 商家基础后台（在现有前端扩展）+ 微信/短信通知 | 免费版 + 99元 + 199元 |
| **第二优先级** | 会员管理 + 次卡/储值卡 + 基础营销工具 | 399元经营版 |
| **第三优先级** | 多门店 + 提成核算 + 高级报表 + 独立小程序 | 599元旗舰版 |
