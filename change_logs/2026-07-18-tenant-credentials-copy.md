# 租户管理员账号信息复制功能

## 变更范围

| 模块 | 文件 | 改动 |
|------|------|------|
| 租户管理 | `backend/MinBok/Services/System/TenantService.cs` | 创建租户时管理员账户带入手机号、邮箱、联系人姓名 |
| 商户前端 | `frontend/src/views/system/tenant/index.vue` | 创建成功弹窗加"复制账号密码"按钮 |
| 商户前端 | `frontend/src/views/system/tenant-user/index.vue` | 重置密码对话框加"复制"按钮 + 重置成功结果弹窗 |

## 详细改动

### 1. 后端：管理员账户自动同步租户联系方式

**文件:** `backend/MinBok/Services/System/TenantService.cs`

创建租户时自动生成的管理员账户 `TenantUser` 字段映射调整：

| TenantUser 字段 | 来源 |
|------|------|
| `RealName` | `request.ContactName`（为空时回退到"管理员"） |
| `Phone` | `request.ContactPhone` |
| `Email` | `request.Email` |

**原因:** 之前自动创建的管理员账户只有用户名和密码，没有手机号和邮箱。租户创建表单已收集联系人姓名、电话、邮箱，这些信息天然就是管理员账户的联系方式，应直接同步过去，避免商家登录后还要再补充。

### 2. 商户前端 - 租户创建成功弹窗加复制按钮

**文件:** `frontend/src/views/system/tenant/index.vue`

- `credentials` 状态新增 `tenantCode` 字段
- `handleSubmit` 创建成功时同步填充 `tenantCode`（优先用后端返回值，回退到表单输入值）
- 新增 `copyCredentials()` 函数：将"租户编码、管理员账号、管理员密码"拼成多行文本复制到剪贴板
- 凭证对话框 footer 增加"复制账号密码"按钮（使用 `CopyDocument` 图标）

### 3. 商户前端 - 租户用户重置密码流程增强

**文件:** `frontend/src/views/system/tenant-user/index.vue`

**改动一：重置密码对话框加即时复制按钮**

在密码输入框右侧按钮组中，除了原有的"随机生成"按钮，新增"复制"图标按钮：
- 调用 `copyPassword(text)` 复制当前密码框内容
- 用户可以随时复制手动输入或随机生成的密码

**改动二：新增"密码重置成功"结果对话框**

提交成功后不再仅显示 `ElMessage` 提示，而是改为弹出一个独立的结果对话框：
- 显示用户名 + 新密码
- 提供"复制账号密码"按钮（与租户创建成功弹窗风格一致）
- 关闭前有警告提示"关闭后不再显示"

**改动三：状态与函数新增**
- `resetResultVisible` / `resetResult` 状态
- `copyPassword(text)` 复制单条密码
- `copyResetResult()` 复制"用户名 + 新密码"组合文本
- `handleResetPwd` 提交成功后切换到结果对话框

## 验证

- `cd backend/MinBok && dotnet build` - 后端编译通过（仅 MinBok.exe 文件锁定错误，重启 API 后即生效）
- `cd frontend && npm run build` - 前端构建通过（11.39s）

## 使用流程

### 创建租户
1. 商户平台 -> 系统管理 -> 租户管理 -> 新增租户
2. 填写租户名称、联系人、电话、邮箱等
3. 提交后弹出"租户创建成功"对话框
4. 点击"复制账号密码"将账号信息复制到剪贴板，再发给商家

### 重置密码
1. 商户平台 -> 系统管理 -> 租户用户管理
2. 点击某用户的"重置密码"
3. 在弹窗中手动输入或点击随机生成按钮，可随时点击复制按钮复制当前密码
4. 点击"确认"提交，弹出"密码重置成功"对话框
5. 点击"复制账号密码"将用户名+新密码复制到剪贴板，发给商家
