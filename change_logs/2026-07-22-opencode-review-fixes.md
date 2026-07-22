# OpenCode 审查问题修复

## 修复内容

### 1. Mock模式安全风险（高优先级）
- **文件**: `backend/MinBok/Services/Client/ClientAuthService.cs`
- **问题**: `MockEnabled` 在生产环境可能被误开
- **修复**: 注入 `IHostEnvironment`，将条件改为 `_config.GetValue<bool>("WeChat:MockEnabled") && _env.IsDevelopment()`
- **编译**: 0 错误

### 2. Promise包装冗余（低优先级）
- **文件**: `minbok-miniapp/src/store/auth.ts`
- **问题**: `wechatLogin` 是 async 函数，内部却用 `new Promise` 包装
- **修复**: 去掉 Promise 包装，直接使用 async/await + throw

### 3. 前端内联样式（低优先级）
- **文件**: `minbok-miniapp/src/pages/login/index.vue`
- **问题**: 微信登录按钮使用 `custom-style` 内联样式
- **修复**: 改为 `.wechat-btn` class，使用 CSS 变量覆盖 uView 按钮主题色