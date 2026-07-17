# 预约SaaS项目 完整工程结构与依赖清单（.NET 8 + Vue3 + uni-app）
本方案严格匹配MVP阶段轻量化开发需求，拒绝过度分层与复杂设计，兼顾开发效率与后续规模化扩展性，完全对齐多租户预约SaaS的业务特性与五档定价权限体系，可直接用于项目初始化。

---

## 一、后端 .NET 8 项目（Furion + SqlSugar 技术栈）
基于 **.NET 8 LTS + Furion v4.x 框架 + SqlSugar ORM** 搭建，是国内中小SaaS项目的最优.NET技术组合：自带多租户、权限、缓存、事件总线等全套能力，开发效率远超原生.NET Core，SqlSugar的多租户插件可从框架层面杜绝数据串号风险。

### 1. 核心NuGet依赖清单
| 分类 | 依赖包 | 核心作用 |
| :--- | :--- | :--- |
| 核心框架 | Furion | 企业级.NET基础框架，集成依赖注入、配置、日志、鉴权、过滤器等全套能力 |
| ORM与多租户 | SqlSugarCore | 国产ORM天花板，内置多租户全局过滤器，自动拼接租户ID，支持共享数据库共享表架构 |
| 缓存与分布式锁 | StackExchange.Redis | Redis客户端，实现热点数据缓存、预约分布式锁、接口限流、会话存储 |
| 微信生态 | SKIT.FlurlHttpClient.Wechat.TenpayV3 | 微信支付V3接口SDK，支持服务商模式，规避二清风险 |
|  | Senparc.Weixin.MP | 微信公众号/小程序授权、订阅消息推送SDK |
| 基础设施 | Aliyun.Sms.Core | 阿里云短信服务SDK，预约短信通知 |
|  | Aliyun.OSS.SDK.NetCore | 阿里云对象存储SDK，商家图片/文件存储 |
| 工具组件 | Mapster | 高性能对象映射工具，替代AutoMapper，DTO与实体快速转换 |
|  | Newtonsoft.Json | 统一JSON序列化处理 |


### 2. 项目分层与目录结构
解决方案命名 `ReservationSaaS`，采用三层轻量化架构，MVP阶段无需拆分更多类库，后续规模化可平滑扩展。

```plain
ReservationSaaS.sln
├── ReservationSaaS.Web.Entry          # 入口层（启动项目，仅放启动配置）
│   ├── Program.cs                     # 项目启动入口
│   ├── appsettings.json               # 全局配置（数据库、Redis、微信、短信）
│   ├── appsettings.Development.json   # 开发环境配置
│   └── Furion.json                    # Furion框架配置
│
├── ReservationSaaS.Core               # 领域核心层（实体、公共常量、基础组件）
│   ├── Entities                       # 数据库实体
│   │   ├── System                     # 平台系统实体（租户、套餐、平台账号）
│   │   │   ├── TenantInfo.cs          # 租户（商家）基础信息
│   │   │   ├── TenantPackage.cs       # 商家套餐与权限配置
│   │   │   └── SysUser.cs             # 平台管理员账号
│   │   └── Business                   # 业务实体（按模块拆分）
│   │       ├── Reservation/           # 预约订单、时段、资源实体
│   │       ├── Store/                 # 门店、员工/技师、排班实体
│   │       ├── Member/                # 会员、客户档案实体
│   │       ├── Card/                  # 次卡、储值卡、核销记录实体
│   │       └── Marketing/             # 优惠券、营销活动实体
│   ├── Enums                          # 全局枚举（订单状态、套餐类型、资源类型）
│   ├── Common                         # 公共组件
│   │   ├── Constants.cs               # 全局常量
│   │   ├── JwtSettings.cs             # JWT配置
│   │   └── MultiTenantConfig.cs       # 多租户配置
│   └── Dtos                           # 通用输入输出DTO基类
│
├── ReservationSaaS.Application        # 业务应用层（核心业务逻辑、服务、DTO）
│   ├── Modules                        # 业务模块（与实体一一对应）
│   │   ├── Tenant/                    # 租户管理、套餐开通、续费升降级
│   │   │   ├── ITenantService.cs
│   │   │   ├── TenantService.cs
│   │   │   └── Dtos/
│   │   ├── Reservation/               # 预约核心引擎、时段校验、订单流转
│   │   ├── Store/                     # 门店、员工、排班管理
│   │   ├── Member/                    # 会员、客户管理
│   │   ├── Card/                      # 卡项创建、核销、余额管理
│   │   ├── Marketing/                 # 优惠券、营销活动
│   │   └── Report/                    # 经营数据统计、报表导出
│   └── Infrastructure                 # 基础服务封装
│       ├── WechatService.cs           # 微信登录、支付、消息封装
│       ├── SmsService.cs              # 短信发送封装
│       └── OssService.cs              # 文件上传封装
│
└── ReservationSaaS.Web.Core           # Web接口层（控制器、过滤器、中间件）
    ├── Controllers                    # 接口控制器，按业务模块拆分
    │   ├── Platform/                  # 平台管理端接口
    │   ├── Merchant/                  # 商家端接口
    │   ├── Staff/                     # 员工/技师端接口
    │   └── Client/                    # C端用户接口
    ├── Filters                        # 全局过滤器
    │   ├── MultiTenantFilter.cs       # 多租户上下文解析过滤器
    │   ├── PackagePermissionFilter.cs # 套餐权限校验过滤器（核心：控制五档功能权限）
    │   └── GlobalExceptionFilter.cs   # 全局异常处理
    └── Middlewares                    # 自定义中间件
```

### 3. 核心开发约定
1. **多租户强制隔离**：所有业务表携带`TenantId`字段，通过SqlSugar全局多租户过滤器自动拼接查询条件，禁止业务代码手动拼接，从框架层面杜绝跨商家数据串号。
2. **套餐权限控制**：自定义`[PackagePermission]`特性，标注接口对应的最低可用套餐，过滤器自动校验当前商家套餐等级，未开通的功能直接拦截，完美匹配五档定价体系。
3. **预约防超卖**：预约提交接口统一使用`Redis分布式锁`，锁Key格式为`tenant:{id}:resource:{资源id}:slot:{时段编号}`，锁定后二次校验数据库库存，兜底用数据库唯一索引。
4. **统一接口规范**：所有接口返回统一格式`{code, msg, data}`，异常统一捕获处理，前端无需单独处理错误格式。

---

## 二、前端 PC 商家管理后台（Vue3 + Vite + Element Plus）
面向商家管理员与平台运营人员，用于复杂配置、数据报表、批量操作，采用国内SaaS后台标配技术栈，大量成熟组件可直接复用。

### 1. 核心npm依赖清单
```json
{
  "核心框架": {
    "vue": "^3.4.0",
    "vue-router": "^4.3.0",
    "pinia": "^2.1.7",
    "vite": "^5.2.0"
  },
  "UI组件": {
    "element-plus": "^2.7.0",
    "@element-plus/icons-vue": "^2.3.1"
  },
  "工具库": {
    "axios": "^1.7.0",
    "dayjs": "^1.11.11",
    "echarts": "^5.5.0",
    "nprogress": "^0.2.0"
  },
  "工程化": {
    "sass": "^1.77.0",
    "unplugin-auto-import": "^0.17.6",
    "unplugin-vue-components": "^0.27.0"
  }
}
```

### 2. 项目目录结构
```plain
merchant-admin/
├── public/                    # 静态公共资源
├── src/
│   ├── api/                   # 接口请求，按业务模块拆分
│   │   ├── reservation.js     # 预约管理接口
│   │   ├── store.js           # 门店/员工接口
│   │   ├── member.js          # 会员接口
│   │   ├── card.js            # 卡项接口
│   │   └── user.js            # 登录/账号接口
│   ├── assets/                # 样式、图片等静态资源
│   ├── components/            # 全局公共组件
│   │   ├── CommonTable.vue    # 封装表格组件
│   │   ├── ScheduleCalendar.vue # 排班日历组件
│   │   └── PackageLimitTip.vue # 套餐未开通提示组件
│   ├── views/                 # 页面文件，按业务模块拆分
│   │   ├── login/             # 登录页
│   │   ├── dashboard/         # 首页数据看板
│   │   ├── reservation/       # 预约订单管理
│   │   ├── schedule/          # 排班管理
│   │   ├── member/            # 会员客户管理
│   │   ├── card/              # 卡项管理
│   │   ├── marketing/         # 营销工具
│   │   ├── report/            # 数据报表
│   │   └── setting/           # 门店设置、系统配置
│   ├── router/                # 路由配置
│   │   ├── index.js           # 路由入口
│   │   └── permission.js      # 路由守卫+套餐权限校验
│   ├── store/                 # Pinia状态管理
│   │   ├── user.js            # 用户信息、租户信息
│   │   └── app.js             # 全局配置、菜单状态
│   ├── utils/                 # 工具函数
│   │   ├── request.js         # axios封装、拦截器
│   │   ├── auth.js            # 权限判断
│   │   └── format.js          # 时间、金额格式化
│   ├── App.vue
│   └── main.js
├── vite.config.js
└── package.json
```

### 3. 核心开发约定
1. **双层权限控制**：路由守卫做页面级套餐权限拦截，按钮级权限通过自定义指令`v-package`控制，未开通的功能直接隐藏或显示升级提示。
2. **请求统一封装**：axios拦截器自动携带租户标识、Token，统一处理401、403、套餐权限不足等异常。
3. **行业模板化**：商家注册选行业后，后台自动加载对应行业的默认配置项与菜单，减少商家上手成本。

---

## 三、uni-app 多端小程序（C端预约+商家/技师移动端）
采用 **uni-app Vue3 + Vite + uView Plus** 技术栈，一套代码同时编译微信小程序、H5，同时承载C端用户预约、商家移动端管理、技师核销三个角色场景，最大化复用代码，降低开发与维护成本。

### 1. 核心依赖
+ 框架：uni-app Vue3 Vite版
+ UI组件库：uview-plus
+ 状态管理：pinia
+ 请求库：uni-ajax（封装后的uni.request）

### 2. 项目目录结构
```plain
reservation-mini/
├── src/
│   ├── pages/                 # 页面文件，按角色拆分三大模块
│   │   ├── customer/          # C端普通用户模块
│   │   │   ├── index/         # 首页（服务列表、门店信息）
│   │   │   ├── reserve/       # 预约流程页（选服务、选时段、填信息）
│   │   │   ├── order/         # 我的预约、订单详情
│   │   │   └── mine/          # 个人中心、会员、卡包
│   │   ├── merchant/          # 商家管理员模块
│   │   │   ├── home/          # 商家数据看板
│   │   │   ├── order/         # 预约订单管理
│   │   │   ├── schedule/      # 排班调整
│   │   │   └── member/        # 会员管理
│   │   └── staff/             # 技师/员工模块
│   │       ├── schedule/      # 我的排班
│   │       ├── order/         # 我的预约单
│   │       └── verify/        # 扫码核销页
│   ├── components/            # 全局公共组件
│   │   ├── TimeSlotPicker.vue # 预约时段选择器（核心复用组件）
│   │   ├── OrderCard.vue      # 预约订单卡片
│   │   └── VerifyCode.vue     # 核销码展示组件
│   ├── api/                   # 接口请求，与后台模块对齐
│   ├── store/                 # Pinia状态管理
│   │   ├── user.js            # 用户信息、角色判断
│   │   └── reserve.js         # 预约临时数据存储
│   ├── utils/                 # 工具函数
│   │   ├── request.js         # 请求封装
│   │   ├── wechat.js          # 微信登录、订阅消息、支付封装
│   │   └── auth.js            # 角色权限判断
│   ├── static/                # 静态图片资源
│   ├── App.vue
│   ├── main.js
│   └── pages.json             # 路由与tabBar配置
├── vite.config.js
├── manifest.json              # 小程序、H5打包配置
└── package.json
```

### 3. 核心开发约定
1. **角色路由分发**：登录后根据账号角色（客户/商家/技师）自动跳转对应首页，通过路由守卫拦截越权页面访问，一套小程序承载三个端，无需维护多个项目。
2. **微信生态适配**：统一封装微信登录、手机号授权、订阅消息申请、微信支付，预约提交后自动触发订阅消息授权，降低用户爽约率。
3. **行业差异化渲染**：根据商家行业类型，动态渲染预约页样式（比如场馆类显示场地列表、美业类优先展示技师选择），无需多套页面。

---

## 四、MVP阶段开发优先级建议
1. **第一优先级（上线必备）**：多租户体系 + 预约核心引擎 + C端预约小程序 + 商家基础后台 + 微信/短信通知，跑通免费版+99元+199元三档核心功能。
2. **第二优先级（上线后2周内）**：会员管理 + 次卡/储值卡 + 基础营销工具，开放399元经营版。
3. **第三优先级（规模化阶段）**：多门店管理 + 提成核算 + 高级报表 + 独立小程序，开放599元旗舰版。

需要我补充核心业务表的SQL建表语句，或者预约提交接口的完整代码示例吗？

