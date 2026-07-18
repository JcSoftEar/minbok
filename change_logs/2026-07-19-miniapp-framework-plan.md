# C 端小程序初始框架搭建计划

## 日期
2026-07-19

## Context

MinBok 项目当前已完成 Phase 1-4（基础设施、租户体系、资源配置、预约引擎），两端 PC（商户/租户）均已上线 Playwright E2E 测试。**Phase 5 - C 端微信小程序**是下一步核心：让终端用户能通过小程序完成预约全流程。

当前后端**完全没有 C 端接口**（无 `ClientAuthController`，所有业务接口都需要租户 JWT），`Customer` 模型只有 Name/Phone/Remark 三个字段。本次任务是**先搭好初始框架**，让前后端能跑通最小链路（手机号验证码登录 -> 首页门店列表 -> 个人中心），后续业务细节再沟通。

## 技术选型（用户已确认）

- **小程序**：uni-app + Vue 3 + Vite + **TypeScript**（与 C# DTO 类型对齐）
- **UI 库**：**uView Plus**
- **后端**：一起搭最小骨架，新增 `Controllers/Client/` 目录 + `Services/Client/` 服务
- **登录方式**：先简化为**手机号 + 验证码**（验证码固定 `1234`），微信 `wx-login` 等企业 AppId 准备好再接

## 后端改动清单

### 1. 扩展 Customer 模型
**文件:** `backend/MinBok/Models/Customer.cs`
- 新增字段：`Avatar`（string?）、`Gender`（int?）、`LastLoginTime`（DateTime?）、`OpenId`（string?，预留微信对接）
- 不破坏现有租户端逻辑（字段都可空）

### 2. 生成迁移
```bash
cd backend/MinBok && dotnet ef migrations add ExtendCustomerForClient
```

### 3. 新增 ClientAuthService
**文件:** `backend/MinBok/Services/Client/ClientAuthService.cs`
- `SendSmsCode(phone)` - 返回固定验证码 `1234`（控制台输出，模拟短信）
- `LoginByPhone(tenantId, phone, code)` - 校验验证码 -> 按 `TenantId + Phone` 查找/创建 Customer -> 更新 LastLoginTime -> 签发 client JWT
- `GetProfile(clientId)` - 返回客户信息
- `UpdateProfile(clientId, request)` - 更新姓名/头像
- JWT claim 包含：`client_id`、`tenant_id`、`user_type=client`（与现有 admin/tenant 区分）
- 复用现有 `JwtService` 签发逻辑（如有），否则参考 `TenantAuthService` 的实现

### 4. 新增 DTO
**文件:** `backend/MinBok/DTOs/ClientDtos.cs`
- `SendSmsCodeRequest { Phone }`
- `ClientLoginRequest { Phone, Code }`
- `ClientLoginResponse { Token, Customer }`
- `UpdateClientProfileRequest { Name?, Avatar? }`

### 5. 新增 C 端控制器目录 `Controllers/Client/`
所有控制器路由前缀 `api/v1/client/`：

| 控制器 | 路由 | 方法 | 鉴权 |
|---|---|---|---|
| `ClientAuthController` | `/auth` | `POST /send-sms`、`POST /login`、`GET /me`、`PUT /me` | 前两个 AllowAnonymous，后两个 Authorize |
| `ClientStoreController` | `/stores` | `GET /`、`GET /{id}` | AllowAnonymous |
| `ClientServiceController` | `/services` | `GET /categories`、`GET /items` | AllowAnonymous |
| `ClientStaffController` | `/staff` | `GET /?storeId=`、`GET /schedules?staffId=&date=` | AllowAnonymous |
| `ClientReservationController` | `/reservations` | `POST /`、`GET /mine`、`GET /{id}`、`PUT /{id}/cancel` | Authorize |

**鉴权策略：**
- 公开接口加 `[AllowAnonymous]`，从 `X-Tenant-Id` 请求头解析租户（已有 `TenantMiddleware` 支持）
- 鉴权接口加 `[Authorize]` + 自定义 `[ClientAuthorize]` 特性（校验 `user_type=client` claim），避免 client token 调用租户端接口

### 6. 新增 ClientAuthorize 特性
**文件:** `backend/MinBok/Middleware/ClientAuthorizeAttribute.cs` 或复用现有 `PermissionAuthorizationFilter` 逻辑
- 简化方案：在控制器中通过 `User.FindFirst("user_type")?.Value == "client"` 判断即可，不引入新过滤器

### 7. 调整 TenantMiddleware（如需要）
**文件:** `backend/MinBok/Middleware/TenantMiddleware.cs`
- 当前已支持 JWT claim `tenant_id` 和 `X-Tenant-Id` 头，C 端 JWT 也会带 tenant_id claim，无需改动

### 8. 注册服务
**文件:** `backend/MinBok/Program.cs`
- `builder.Services.AddScoped<ClientAuthService>();`

## 前端改动清单（新建 uni-app 项目）

### 1. 项目脚手架
```bash
cd F:\Projects\JCsoft\minbok
npx degit dcloudio/uni-preset-vue#vite-ts minbok-miniapp
cd minbok-miniapp && npm install
npm install uview-plus    # UI 库
npm install pinia          # 状态管理
```

### 2. 目录结构
```
minbok-miniapp/
├── src/
│   ├── api/                    # 按模块拆分
│   │   ├── auth.ts            # sendSmsCode / login / getMe / updateMe
│   │   ├── store.ts           # getStores / getStoreDetail
│   │   ├── service.ts         # getCategories / getItems
│   │   ├── staff.ts           # getStaff / getSchedules
│   │   └── reservation.ts     # create / getMine / getDetail / cancel
│   ├── pages/                 # 业务页面
│   │   ├── index/index.vue         # 首页（门店列表）
│   │   ├── store/detail.vue        # 门店详情
│   │   ├── service/list.vue        # 服务列表
│   │   ├── booking/create.vue      # 创建预约（占位）
│   │   ├── booking/success.vue     # 预约成功（占位）
│   │   ├── order/list.vue         # 我的预约
│   │   ├── order/detail.vue       # 预约详情
│   │   ├── profile/index.vue      # 个人中心
│   │   └── login/index.vue        # 登录页
│   ├── store/
│   │   ├── auth.ts            # token + 客户信息 + 登录/登出
│   │   └── tenant.ts          # 租户上下文（tenantId + 租户信息）
│   ├── utils/
│   │   ├── request.ts         # uni.request Promise 封装 + 拦截器
│   │   ├── auth.ts            # token 存取（uni.setStorageSync）
│   │   └── format.ts          # 日期/价格格式化
│   ├── components/            # 公共组件（业务卡片等）
│   ├── static/                # tabBar 图标（81x81px）
│   ├── styles/
│   │   └── variables.scss     # 主题色 #6366F1（与 PC 端一致）
│   ├── types/
│   │   ├── api.d.ts           # ApiResponse<T> 等通用类型
│   │   └── models.d.ts        # Store/ServiceItem/Reservation 等业务类型
│   ├── App.vue
│   ├── main.ts
│   ├── pages.json             # 页面注册 + tabBar 配置
│   ├── manifest.json         # mp-weixin.appid 占位
│   └── uni.scss
├── .env.development           # VITE_API_BASE=http://localhost:7300
├── .env.production            # VITE_API_BASE=https://api.minbok.com
├── package.json
├── tsconfig.json
└── vite.config.ts
```

### 3. 关键配置文件

**`pages.json` - tabBar 三个 Tab：**
- 首页（`pages/index/index`）
- 我的预约（`pages/order/list`）
- 个人中心（`pages/profile/index`）

**`manifest.json` - 微信小程序配置：**
- `mp-weixin.appid`：占位 `YOUR_APPID`，开发者工具中替换
- `mp-weixin.setting.urlCheck`：开发环境关闭，便于 localhost 调试

**`vite.config.ts`：**
- 引入 `@dcloudio/vite-plugin-uni`
- 引入 uView Plus 自动按需引入插件

### 4. 网络请求封装
**`src/utils/request.ts`**：
- 基于 `uni.request` 封装 Promise（**不用 axios**，小程序兼容性更好）
- 请求拦截：从 storage 读 token -> 附加 `Authorization: Bearer <token>`；从 storage 读 tenantId -> 附加 `X-Tenant-Id` 头
- 响应拦截：
  - HTTP 401 -> 清 token + `uni.reLaunch` 到登录页
  - 业务 `code !== 200` -> `uni.showToast` 显示 message
  - 业务 `code === 410` -> 套餐到期弹窗（参考 PC 端逻辑）
- 返回值：`ApiResponse<T>` 的 `data` 字段

### 5. 状态管理（Pinia）
**`src/store/auth.ts`**：
- state: `token`、`customer`（{ id, name, phone, avatar }）
- actions: `sendSmsCode(phone)`、`login(phone, code)`、`fetchProfile()`、`logout()`
- token 持久化用 `uni.setStorageSync('token', token)`

**`src/store/tenant.ts`**：
- state: `tenantId`、`tenantInfo`（{ name, logo, contactPhone }）
- 启动时从 URL query 读 `tenantId`（扫码进入），存 storage
- 后续请求自动从 storage 读取并附加到请求头

### 6. 核心页面（最小可跑通版本）

**登录页 `pages/login/index.vue`：**
- 手机号输入 + 验证码输入 + 发送验证码按钮（60s 倒计时）
- 登录按钮调 `clientLogin(phone, code)`
- 登录成功 `uni.reLaunch` 到首页

**首页 `pages/index/index.vue`：**
- 顶部显示租户名称
- 门店列表（卡片展示：名称、地址、营业时间）
- 点击进入门店详情（占位）

**个人中心 `pages/profile/index.vue`：**
- 顶部头像 + 昵称
- 菜单：我的预约、个人信息、退出登录
- 未登录时显示"点击登录"

**我的预约 `pages/order/list.vue`：**
- 预约列表（按状态分组 Tab）
- 调 `GET /api/v1/client/reservations/mine`

### 7. 启动流程
**`App.vue` `onLaunch`：**
1. 从 URL query 解析 `tenantId`（扫码进入场景）
2. 调 `GET /api/v1/client/tenant/info` 获取租户信息（展示品牌）
3. 检查 token -> 有 token 调 `fetchProfile()` 验证有效性
4. 无 token -> 跳转登录页

## 验证

### 后端验证
1. `cd backend/MinBok && dotnet build` - 编译通过
2. `dotnet ef database update` - 迁移应用成功
3. `dotnet run` 启动 API（端口 7300）
4. Swagger 测试：
   - `POST /api/v1/client/auth/send-sms` 返回 `{ code: 200, message: "验证码已发送" }`，控制台输出 `1234`
   - `POST /api/v1/client/auth/login` 用手机号 + `1234` 返回 `{ token, customer }`
   - `GET /api/v1/client/stores` 带 `X-Tenant-Id` 头返回门店列表
   - `GET /api/v1/client/auth/me` 带 client token 返回客户信息

### 前端验证
1. `cd minbok-miniapp && npm run dev:mp-weixin` - 编译成功，产物在 `dist/dev/mp-weixin`
2. 微信开发者工具导入 `dist/dev/mp-weixin` 目录
3. 在开发者工具中：
   - 首页显示门店列表
   - 点击"个人中心"未登录状态显示"点击登录"
   - 进入登录页，输入手机号 -> 点发送验证码 -> 输入 `1234` -> 点登录
   - 登录成功跳转回个人中心，显示客户信息
4. Chrome 浏览器访问 `http://localhost:5173`（H5 调试模式）也能跑通

## 不在本次范围

以下内容本次不实现，留待后续沟通：
- 预约创建完整流程（选服务/员工/时段）
- 排班查询与可用时段计算
- 微信 wx-login 真实对接（需要企业 AppId）
- 微信支付集成
- 短信真实发送（阿里云短信）
- 客户历史预约查看
- 订单取消/改约完整逻辑
