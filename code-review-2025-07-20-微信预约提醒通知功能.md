# 微信预约提醒通知功能代码审查报告

**审查日期**: 2025-07-20  
**审查范围**: 
- `backend/MinBok/Services/Client/WechatNotifyService.cs`
- `backend/MinBok/BackgroundServices/ReminderBackgroundService.cs`
- `minbok-miniapp/src/utils/notify.ts`
- `minbok-miniapp/src/pages/booking/success.vue`
- `backend/MinBok/Models/Customer.cs`

---

## 1. 总体评估

| 方面 | 评分 | 说明 |
|------|------|------|
| 线程安全 | ⚠️ 中等 | access_token缓存基本安全，但定时任务去重机制有缺陷 |
| 异常处理 | ⚠️ 中等 | 有基础异常处理，但缺乏降级策略和重试机制 |
| 代码风格 | ✅ 良好 | 整体风格统一，符合项目约定 |
| 安全性 | ⚠️ 中等 | 缺少敏感信息保护和租户隔离验证 |

---

## 2. 详细问题清单

### 🔴 高优先级问题

#### 问题 1: 定时任务去重机制不可靠
**位置**: `ReminderBackgroundService.cs:15-17`
```csharp
private static readonly HashSet<long> _notifiedSet = [];
private static readonly object _lock = new();
```
**问题描述**:
- 使用内存 HashSet 去重，服务重启后会丢失已发送记录，可能导致重复发送
- 没有持久化已发送状态
- 没有过期清理机制，内存会无限增长

**建议修复**:
```csharp
// 方案：使用数据库表或Redis持久化已发送记录
// 新增表：tenant_notification_log (ReservationId, SentTime, Type)
// 或者使用带过期时间的 MemoryCache
private static readonly MemoryCache _notificationCache = new(new MemoryCacheOptions());

// 检查时使用：
if (_notificationCache.TryGetValue(reservationId, out _))
    continue;

// 发送成功后设置：
_notificationCache.Set(reservationId, true, TimeSpan.FromHours(24));
```

---

#### 问题 2: WechatNotifyService 缺少租户隔离
**位置**: `WechatNotifyService.cs`
**问题描述**:
- 当前服务是单例/Scoped，但没有考虑多租户场景
- 不同租户应该使用不同的 AppId/AppSecret
- access_token 缓存没有按租户隔离

**建议修复**:
- 参考项目的 `TenantContext` 模式
- 缓存 Key 包含 TenantId: `$"WeChatAccessToken:{tenantId}"`
- 从租户配置中读取 AppId/AppSecret，而不是全局配置

---

### 🟡 中优先级问题

#### 问题 3: 缺少 API 调用重试机制
**位置**: `WechatNotifyService.cs:102-137`
**问题描述**:
- 微信 API 调用失败时直接返回 false，没有重试
- 网络波动或临时限流时没有降级策略

**建议修复**:
```csharp
private async Task<bool> SendWithRetryAsync(Func<Task<bool>> action, int maxRetries = 3)
{
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            var result = await action();
            if (result) return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "发送失败，重试 {Retry}/{MaxRetries}", i + 1, maxRetries);
        }
        await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, i))); // 指数退避
    }
    return false;
}
```

---

#### 问题 4: access_token 刷新没有处理并发刷新导致的浪费
**位置**: `WechatNotifyService.cs:36-72`
**问题描述**:
- 双重检查锁基本正确，但锁释放后其他线程可能再次刷新
- 虽然不会出错，但在高并发下可能产生不必要的 API 调用

**建议**: 当前实现可接受，若需优化可考虑 `Lazy<T>` 模式

---

#### 问题 5: 订阅消息失败没有记录和告警
**位置**: `WechatNotifyService.cs:123-128`
**问题描述**:
- 发送失败只记录日志，没有持久化
- 无法追踪哪些用户没有收到通知
- 缺少告警机制

**建议**: 新增通知发送日志表，记录失败原因，支持人工重试

---

### 🟢 低优先级问题

#### 问题 6: 前端没有保存用户订阅状态
**位置**: `success.vue:31-47`
**问题描述**:
- 用户是否接受订阅只在本地判断，没有上报后端
- 后端无法知道应该给哪些用户发送通知

**建议**: 新增 API 记录用户订阅状态

---

#### 问题 7: Customer.OpenId 字段注释不准确
**位置**: `Customer.cs:27`
```csharp
/// <summary>微信 OpenId，预留对接微信小程序登录</summary>
```
**问题描述**: 该功能已经在使用，不是"预留"

---

## 3. 代码风格一致性检查

✅ **符合项目约定的方面**:
- 使用 `!` 后缀处理可为空引用注入
- 日志使用结构化日志 (`{OpenId}` 占位符)
- 异步方法正确使用 `Async` 后缀
- 命名规范统一

⚠️ **可改进的方面**:
- `WechatNotifyService` 中的魔法字符串建议提取为常量
- 部分方法可进一步拆分以降低复杂度

---

## 4. 安全建议

1. **敏感信息保护**: AppId/AppSecret 建议使用 Secret Manager 或 Azure KeyVault，不要直接放在 appsettings.json
2. **请求限流**: 微信 API 有调用频率限制，建议增加客户端限流
3. **数据验证**: 发送订阅消息前验证 OpenId 格式和租户归属

---

## 5. 修复优先级建议

| 优先级 | 问题 | 预计工作量 |
|--------|------|------------|
| P0 | 定时任务去重持久化 | 2h |
| P1 | 增加重试机制 | 1h |
| P1 | 多租户支持改造 | 4h |
| P2 | 通知发送日志 | 3h |
| P2 | 前端订阅状态上报 | 2h |

