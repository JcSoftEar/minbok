# Phase 5 - C 端小程序初始框架搭建

## 概述

本次交付 MinBok 项目 Phase 5 的初始框架，让 C 端用户能通过微信小程序完成最小链路：手机号验证码登录 -> 首页门店列表 -> 个人中心。

后端新增 C 端 API 骨架（`Controllers/Client/` + `Services/Client/`），扩展 Customer 模型；前端新建 uni-app 项目（Vue 3 + TypeScript + uView Plus + Pinia），包含 9 个核心页面和完整网络请求封装。

## 后端变更

### 模型扩展
- **`backend/MinBok/Models/Customer.cs`** — 新增 4 个可空字段：`Avatar`（string?）、`Gender`（byte?）、`OpenId`（string?，预留微信对接）、`LastLoginTime`（DateTime?）
- **迁移** — `Migrations/20260718164320_ExtendCustomerFieldsV2.cs`（添加 Avatar、Gender、LastLoginTime、OpenId 列到 sys_customer 表），下次 API 启动时自动应用

### DTO
- **`backend/MinBok/DTOs/ApiResponse.cs`** — 新增 `SendSmsCodeRequest`、`ClientLoginRequest`、`ClientLoginResponse`、`CustomerInfo`、`UpdateClientProfileRequest`、`ClientTenantInfo`

### 服务层
- **`backend/MinBok/Services/Client/ClientAuthService.cs`** — 手机号+验证码登录（验证码固定 `1234`）、签发含 `user_type=client` claim 的 JWT（30 天有效期）、客户信息查询/修改
- **`backend/MinBok/Services/Client/ClientBizService.cs`** — 公开查询：租户信息、门店列表/详情、服务分类/项目、员工列表、排班查询
- **`backend/MinBok/Services/Client/ClientReservationService.cs`** — 我的预约列表、预约详情、创建预约、取消预约

### 控制器
- **`backend/MinBok/Controllers/Client/ClientAuthController.cs`** — `POST /api/v1/client/auth/send-sms`、`POST /api/v1/client/auth/login`（AllowAnonymous）、`GET /me`、`PUT /me`（Authorize）
- **`backend/MinBok/Controllers/Client/ClientTenantController.cs`** — `GET /api/v1/client/tenant/info`（AllowAnonymous）
- **`backend/MinBok/Controllers/Client/ClientStoreController.cs`** — `GET /api/v1/client/stores`、`GET /{id}`（AllowAnonymous）
- **`backend/MinBok/Controllers/Client/ClientServiceController.cs`** — `GET /api/v1/client/services/categories`、`GET /items`（AllowAnonymous）
- **`backend/MinBok/Controllers/Client/ClientStaffController.cs`** — `GET /api/v1/client/staff`、`GET /schedules`（AllowAnonymous）
- **`backend/MinBok/Controllers/Client/ClientReservationController.cs`** — `POST /`、`GET /mine`、`GET /{id}`、`PUT /{id}/cancel`（Authorize）

### 注册
- **`backend/MinBok/Program.cs`** — 注册 `ClientAuthService`、`ClientBizService`、`ClientReservationService` 为 Scoped

## 前端变更

### 项目脚手架
- **`minbok-miniapp/`** — 基于 `dcloudio/uni-preset-vue#vite-ts` 新建的 uni-app + Vue 3 + Vite + TypeScript 项目
- **依赖** — `uview-plus@^3.8.55`（UI 库）、`pinia@^2.3.1`（状态管理）、`sass`（样式编译）

### 配置文件
- **`pages.json`** — 9 个页面注册、3 Tab（首页/预约/我的）、easycom 自动引入 uView Plus 组件
- **`manifest.json`** — mp-weixin 配置（appid 占位、urlCheck 关闭、lazyCodeLoading）
- **`vite.config.ts`** — 代理 `/api` -> `http://localhost:7300`，端口 5173
- **`.env.development`** — `VITE_API_BASE=http://localhost:7300`、`VITE_DEFAULT_TENANT_ID=1`
- **`src/uni.scss`** — 导入 uview-plus 主题变量

### 类型定义
- **`src/types/api.d.ts`** — `ApiResponse<T>`、`PageQuery` 通用类型
- **`src/types/models.d.ts`** — Customer、ClientTenant、Store、ServiceCategory、ServiceItem、Staff、Schedule、Reservation、ReservationItem

### 网络请求封装
- **`src/utils/request.ts`** — 基于 `uni.request` 的 Promise 封装，自动注入 `Authorization`（Bearer token）和 `X-Tenant-Id` 请求头；响应拦截处理：401 清 token 跳登录、410 套餐到期弹窗、非 200 业务码 toast 提示
- **`src/utils/format.ts`** — 日期格式化、价格格式化、预约状态中文映射/颜色

### 状态管理
- **`src/store/auth.ts`** — token、customer、tenantId、isLoggedIn；actions：sendSmsCode、login（持久化 token+tenantId）、fetchProfile、updateProfile、logout、setTenant
- **`src/store/tenant.ts`** — 租户信息加载、缓存状态管理

### 入口文件
- **`src/main.ts`** — 注册 Pinia + uView Plus
- **`src/App.vue`** — `onLaunch` 启动流程：解析 URL tenantId、拉取租户信息、校验 token 有效性

### API 模块
- `src/api/auth.ts` — sendSmsCode / login / getProfile / updateProfile
- `src/api/tenant.ts` — getInfo
- `src/api/store.ts` — getStores / getStoreDetail
- `src/api/service.ts` — getCategories / getItems
- `src/api/staff.ts` — getStaff / getSchedules
- `src/api/reservation.ts` — getMine / getDetail / create / cancel

### 页面（9 个）
| 页面 | 路由 | 功能 |
|---|---|---|
| 首页 | `pages/index/index` | 门店列表 + 租户头部 |
| 门店详情 | `pages/store/detail` | 门店信息 + 查看服务/预约按钮 |
| 服务列表 | `pages/service/list` | 服务项目列表 |
| 创建预约 | `pages/booking/create` | 占位页（显示 storeId/serviceItemId） |
| 预约成功 | `pages/booking/success` | 成功页 + 查看预约/返回首页 |
| 我的预约 | `pages/order/list` | 按状态 Tab 分组的预约列表 |
| 预约详情 | `pages/order/detail` | 完整预约信息 + 取消按钮 |
| 个人中心 | `pages/profile/index` | 头像昵称 + 菜单（我的预约/编辑资料/退出登录） |
| 登录页 | `pages/login/index` | 手机号+验证码输入 + 60s 倒计时 |

## 验证步骤

### 后端
```bash
cd backend/MinBok && dotnet build   # 编译通过
dotnet run                           # 启动 API（端口 7300），自动应用迁移
```

Swagger 测试：
- `POST /api/v1/client/auth/send-sms` — 返回 `{ code: 200 }`，控制台输出 `1234`
- `POST /api/v1/client/auth/login` — 手机号 + `1234` 返回 `{ token, customer }`
- `GET /api/v1/client/stores` — 带 `X-Tenant-Id: 1` 头返回门店列表
- `GET /api/v1/client/auth/me` — 带 client token 返回客户信息

### 前端
```bash
cd minbok-miniapp && npm run dev:mp-weixin   # 编译成功，产物在 dist/dev/mp-weixin
```

微信开发者工具导入 `dist/dev/mp-weixin`：
1. 首页显示门店列表（需要后端运行 + storage 有 tenantId）
2. 个人中心未登录状态显示"点击登录"
3. 登录页输入手机号 -> 发送验证码 -> 输入 `1234` -> 登录成功跳转

## 已知遗留
- 第一个错误迁移 `ExtendCustomerForClient`（只有 Password UpdateData，已应用但无害，可忽略）
- 微信 wx-login 真实对接（需企业 AppId）
- 微信支付集成
- 阿里云短信真实发送
- 预约创建完整流程（选服务/员工/时段、排班可用时段计算）
- 订单取消/改约完整逻辑
- 客户历史预约查看