# 功能对比表

## 变更内容
在首页 `frontend-tenant/src/views/home/index.vue` 的 Features 区下方新增"功能对比表"区域。

## 具体改动
1. **导航栏** — 新增"对比"导航链接，指向 `#compare`
2. **模板** — 新增 `<section id="compare">`，包含：
   - 标题"完整功能对比" + 副标题"来看看每个套餐都有什么"
   - 5 列表格（免费版/基础版/标准版/商务版/企业版），表头含套餐名称和价格（紫色渐变）
   - 7 个模块分组行（预约管理、客户管理、服务管理、门店管理、会员体系、营销工具、数据报表），每行浅色分隔
   - 数据从 `config/pricing.js` 的 `featureRows` 和 `pricingPlans` 动态渲染
3. **脚本** — 导入 `featureRows` 和 `pricingPlans`
4. **样式** — 背景 `#f8fafc`，表格卡片白色圆角阴影，表头紫色渐变，hover 高亮，小屏横向滚动
5. **页脚** — 添加"对比"链接