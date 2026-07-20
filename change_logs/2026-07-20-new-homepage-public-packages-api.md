# 新首页设计 + 套餐动态获取

## 变更内容

### 后端：公开获取套餐列表 API
- **新增** `backend/MinBok/DTOs/PublicPackageResponse.cs` — 公开套餐响应 DTO，包含 id、name、price、period、features、staffLimit、storeLimit、recommended
- **新增** `backend/MinBok/Controllers/Public/PublicController.cs` — 公开控制器，路由 `api/v1/public`
  - `GET /api/v1/public/packages` — 返回所有套餐数据，无需登录，按 Level 排序，Features 从逗号分隔字符串转为数组，Standard 套餐自动标记为 recommended

### 前端-租户：酷炫新首页
- **新增** `frontend-tenant/src/views/home/index.vue` — Stripe/Vercel 风格深色主题首页
  - Hero 区：全屏渐变背景（深色到紫色），大标题 + 副标题 + CTA 按钮（免费注册、登录）
  - 社交证明：1000+ 手艺人选择、50000+ 预约已完成、99.9% 系统稳定率
  - 价格卡片区：5 个套餐横向排列，毛玻璃效果，hover 放大 + 发光边框，推荐套餐突出显示
  - 功能特色区：3 列卡片（预约管理、客户经营、数据报表）
  - 客户评价区：4 条评价，带星级评分
  - FAQ 区：8 条问题，可折叠展开
  - 底部 CTA + Footer
  - 数据从 `GET /api/v1/public/packages` 动态获取，失败时 fallback 到本地硬编码数据
- **新增** `frontend-tenant/src/api/packages.js` — 套餐 API 调用模块

### 前端-租户：路由配置
- **修改** `frontend-tenant/src/router/index.js`
  - `/` 路由指向新 `home/index.vue`
  - 旧定价页保留为 `/pricing-v1` 备用

## 编译验证
- backend: `dotnet build` — 0 error
- frontend-tenant: `npm run build` — 0 error