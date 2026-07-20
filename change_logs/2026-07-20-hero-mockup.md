# 首页 Hero 区域添加产品 Mockup 展示

## 变更内容
在 `frontend-tenant/src/views/home/index.vue` 的 Hero 区域右侧添加了浏览器窗口风格的 Mockup，展示 MinBok 预约后台界面。

## 具体改动
- **模板**: 原有 Hero 文字内容包裹在 `.hero-text` div 中，新增 `.hero-mockup` div 作为右侧栏
- **Mockup 结构**:
  - 浏览器窗口框架（灰色标题栏 + 红/黄/绿三色圆点 + URL 栏）
  - 左侧边栏（4 个菜单项色块，首个高亮为紫色）
  - 预约看板标题 + 工具栏
  - 日历组件（7 列布局，含今日高亮、有预约日期指示点）
  - 预约列表（3 条模拟预约：剪发、染发、护理）
- **CSS**:
  - `.hero-content` 改为 flex 布局，文字左、Mockup 右
  - Mockup 有轻微 3D 透视变换（`rotateY(-2deg) rotateX(2deg)`），hover 时归零
  - 使用白色背景 + 多层阴影营造悬浮感
  - 所有 UI 元素纯 CSS 绘制，无图片依赖
- **响应式**:
  - ≤1024px: 取消 3D 透视，缩小字号和 Mockup 高度
  - ≤768px: 改为纵向堆叠，Mockup 在文字下方

## 未改动
- Hero 现有文字、按钮、统计信息保持不变
- 导航栏和登录入口不变
- 其他 section（Pricing、Features、Reviews、FAQ、CTA、Footer）不变