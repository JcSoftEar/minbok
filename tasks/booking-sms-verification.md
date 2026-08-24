# 预约页面手机验证码功能

## 目标
在公开预约流程中增加手机+验证码验证，确保预约者是真实手机号用户。

## Redis 配置
- 地址：192.168.31.107
- 密码：redis_3FXymm  
- DB Index：10

## 具体改动

### 1. 更新 appsettings.json 的 Redis 配置
文件：`backend/MinBok/appsettings.json`
```json
"Redis": {
    "Configuration": "192.168.31.107:6379,password=redis_3FXymm,defaultDatabase=10"
}
```

### 2. 后端：PublicBookingController 新增验证码 API

文件：`backend/MinBok/Controllers/Client/PublicBookingController.cs`

新增两个端点：

**2a. 发送验证码** `POST /api/v1/public/booking/{tenantId}/send-code`
- 入参：`{ "phone": "13800001111" }`
- 逻辑：
  - 校验手机号格式（11位，1开头）
  - 生成6位验证码，当前 Mock 固定为 "688888"
  - 存入 Redis，key = `booking:code:{tenantId}:{phone}`，TTL = 5分钟
  - 同时存一个发送时间戳 key = `booking:send:{tenantId}:{phone}`，TTL = 60秒（防刷）
  - 返回 `{ "code": 200, "message": "验证码已发送" }`
  - 如果60秒内重复发送，返回错误 "请60秒后再试"

**2b. 验证码校验**（在 CreateReservation 中集成）
- 入参：在现有 `PublicCreateReservationRequest` 中增加 `VerifyCode` 字段
- 提交预约时：
  - 从 Redis 读取 `booking:code:{tenantId}:{phone}`
  - 对比用户提交的验证码
  - 验证通过后删除 Redis 中的验证码（一次性使用）
  - 验证失败返回 "验证码错误或已过期"

### 3. 后端：DTOs 增加字段

文件：`backend/MinBok/DTOs/ApiResponse.cs`

在 `PublicCreateReservationRequest` 类中增加：
```csharp
[Required(ErrorMessage = "验证码不能为空")]
public string VerifyCode { get; set; } = string.Empty;
```

新增 SendCodeRequest：
```csharp
public class SendCodeRequest
{
    [Required(ErrorMessage = "手机号不能为空")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "手机号格式不正确")]
    public string Phone { get; set; } = string.Empty;
}
```

### 4. 前端：public-booking.js 增加 API

文件：`frontend-tenant/src/api/public-booking.js`

新增：
```javascript
export function sendBookingCode(tenantId, data) {
  return publicRequest.post(`/api/v1/public/booking/${tenantId}/send-code`, data)
}
```

### 5. 前端：book.vue 增加验证码 UI

文件：`frontend-tenant/src/views/public/book.vue`

在手机号输入框下方增加：
- 验证码输入框（6位）
- "获取验证码" 按钮
- 点击后 60 秒倒计时
- 提交时带上验证码

### 6. 确保 RedisService 注入到 PublicBookingController

检查 Program.cs 中 RedisService 的注册方式，确保在 PublicBookingController 的构造函数中注入。

## 验证步骤
1. `dotnet build` 编译通过
2. 前端 `npm run dev` (port 7400) 正常运行
3. 测试流程：
   - 打开预约页面
   - 填写手机号 → 点击获取验证码 → 控制台应显示 [SMS Mock] 发送验证码到 xxx：688888
   - 输入 688888 → 提交预约 → 应成功
   - 输入错误验证码 → 提交 → 应提示验证码错误

## 注意事项
- RedisService 在 Program.cs 中已注册为单例，检查是否能直接注入
- 验证码 key 要包含 tenantId，确保不同商家的验证码互不干扰
- 60秒防刷逻辑用 Redis 的 SetNx 实现
- 所有 Redis 操作要 try-catch，Redis 不可用时降级（跳过验证直接放行？还是拒绝？建议：Redis 不可用时拒绝预约，返回提示"系统繁忙，请稍后重试"）
