# UI 设计规范改造

## 依据
基于 UI设计规范.md 文档和参考截图，将后台管理系统从 Element Plus 默认风格切换为"大邦"模板风格。

## 修改内容

### 1. 新建 `design-tokens.css`
Element Plus CSS 变量覆盖：
- 主色 `--el-color-primary: #6366F1`（紫蓝）
- 圆角 `--el-border-radius-base: 12px`，按钮 8px
- 菜单项高度 48px，hover 背景 #F1F5F9

### 2. 更新 `global.scss`
- 主色变量 `$primary-color: #6366F1`
- 页面背景 `$bg-color: #F8FAFC`
- `.page-container` / `.search-form` / `.card`：圆角 4→12px，加柔和阴影
- 新增 dashboard 统计卡片背景色类（stat-bg-pink/orange/green/purple）

### 3. 布局组件改造
- **AppLayout.vue**：侧边栏白色背景+右分割线，主内容区 #F8FAFC，Logo 品牌色
- **Sidebar.vue**：移除暗色主题，选中项 #6366F1 背景白字，hover #F1F5F9
- **SidebarMenuItem.vue**：子菜单选中态继承品牌色
- **Navbar.vue**：高度 60→64px，内边距 0→24px，文字颜色更新

### 4. 登录页
- 渐变背景改为 `#6366F1 → #4F46E5`
- 卡片圆角 12px，阴影带品牌色

### 5. 首页
- 统计卡片改为渐变色背景（粉/橙/绿/紫），模拟参考图风格
- 添加同比/环比趋势文字
