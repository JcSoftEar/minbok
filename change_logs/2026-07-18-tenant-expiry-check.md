# 租户套餐到期校验 + 系统配置联系方式

## 变更范围

| 模块 | 文件 | 改动 |
|------|------|------|
| 后端 | `Services/System/ConfigService.cs` | 新增 `GetConfigValue(string key)` 方法 |
| 后端 | `Services/Tenant/TenantAuthService.cs` | 注入 `ConfigService`，`Login` 中检查套餐到期，到期返回带联系方式的错误 |
| 商户前端 | `views/system/settings/index.vue` | 新增"客服电话"和"客服微信"配置字段 |
| 租户前端 | `utils/request.js` | axios 拦截器对 code 410 用 `ElMessageBox` 显示更明显对话框 |

## 详细改动

### 1. 后端：ConfigService 新增 GetConfigValue

**文件:** `backend/MinBok/Services/System/ConfigService.cs`

```csharp
public async Task<string?> GetConfigValue(string key)
{
    var config = await _db.Configs.FirstOrDefaultAsync(c => c.ConfigKey == key);
    return config?.ConfigValue;
}
```

供其他服务读取单个配置项（如客服联系方式），无需重新封装。

### 2. 后端：租户登录检查套餐到期

**文件:** `backend/MinBok/Services/Tenant/TenantAuthService.cs`

构造函数注入 `ConfigService`，在 `Login` 中校验 `PackageExpireTime`：

```csharp
// 套餐到期校验：PackageExpireTime 存储的是到期日（00:00），加 1 天宽限让到期日当天仍可使用
if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < DateTime.UtcNow)
{
    var phone = await _configService.GetConfigValue("support_phone");
    var wechat = await _configService.GetConfigValue("support_wechat");
    var contactParts = new List<string>();
    if (!string.IsNullOrWhiteSpace(phone)) contactParts.Add($"客服电话：{phone}");
    if (!string.IsNullOrWhiteSpace(wechat)) contactParts.Add($"客服微信：{wechat}");
    var contact = contactParts.Count > 0 ? $"，请联系客服续费（{string.Join("，", contactParts)}）" : "，请联系客服续费";
    return ApiResponse.Error($"您的套餐已于 {tenant.PackageExpireTime.Value:yyyy-MM-dd} 到期{contact}", 410);
}
```

**设计要点:**
- **code 410**: 区别于权限失败的 403，前端可单独识别并用对话框显示
- **加 1 天宽限**: `PackageExpireTime` 存的是到期日（00:00），加 1 天让到期日当天仍可登录
- **联系信息从配置读取**: 客服电话/微信由商户管理员在系统设置中维护，不硬编码

### 3. 商户前端：系统设置新增客服联系方式

**文件:** `frontend/src/views/system/settings/index.vue`

新增"客服联系方式"分区，包含两个字段：
- **客服电话** (`support_phone`) - 如：400-xxx-xxxx
- **客服微信** (`support_wechat`) - 客服微信号

字段同步加入 `form`、`defaults`、`fetchConfig`、`handleSave`、`handleReset`。

**说明文字:** "租户套餐到期时，登录失败提示中将展示以下联系方式供商家续费"

### 4. 租户前端：axios 拦截器对 410 用对话框

**文件:** `frontend-tenant/src/utils/request.js`

```js
if (res.code !== 200) {
  if (res.code === 410) {
    // 套餐到期等需要明显提示的场景，用对话框显示
    ElMessageBox.alert(res.message || '套餐已到期', '提示', {
      confirmButtonText: '我知道了',
      type: 'warning'
    })
  } else {
    ElMessage.error(res.message || '请求失败')
  }
  return Promise.reject(new Error(res.message))
}
```

套餐到期提示从短暂浮层 `ElMessage` 升级为模态对话框 `ElMessageBox`，用户必须点击确认才能关闭，避免错过续费信息。

## 验证

- `cd backend/MinBok && dotnet build` - 编译通过（MinBok.exe 被运行进程锁定，重启 API 后生效）
- `cd frontend && npm run build` - 商户前端构建通过（629ms）
- `cd frontend-tenant && npm run build` - 租户前端构建通过（10.01s）

## 使用流程

### 配置客服联系方式
1. 商户平台 -> 系统管理 -> 系统设置
2. 在"客服联系方式"区域填写"客服电话"和"客服微信"
3. 点击保存

### 租户到期提示
1. 租户套餐到期后，租户用户在租户平台登录
2. 提交登录后弹出模态对话框：
   - 标题："提示"
   - 内容："您的套餐已于 2026-07-18 到期，请联系客服续费（客服电话：400-xxx-xxxx，客服微信：minbok_kefu）"
   - 按钮："我知道了"
3. 用户必须点击确认才能关闭对话框

## 注意事项

- 到期计算加 1 天宽限：用户选"2026-07-18"到期，则 2026-07-19 凌晨才真正禁用
- 未设置 `PackageExpireTime`（null）的租户视为无限制，不受影响
- 客服联系方式为空时，提示信息为"您的套餐已于 yyyy-MM-dd 到期，请联系客服续费"
- 套餐到期不影响商户平台登录，仅影响租户平台登录
