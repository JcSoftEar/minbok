任务：修复 OpenCode 审查发现的注册流程问题

项目路径: /f/projects/企业后台/minbok/backend/MinBok

## 需要修复的问题

### 1. 注册逻辑加事务包裹（高优先级）

文件: Controllers/System/AuthController.cs 中的 Register 方法

问题：创建租户、门店、服务分类等多步操作没有事务，中途失败会留下脏数据。

修复：在 Register 方法开头加事务，所有 SaveChanges 在事务内执行。

```csharp
using var transaction = await _db.Database.BeginTransactionAsync();
try
{
    // ... 原有逻辑 ...
    await _db.SaveChangesAsync();
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

注意：如果 _db.Database 不可用（SQLite 可能需要用 _db.Database.BeginTransaction()），检查一下现有代码里有没有用事务的先例。

### 2. 频率限制改为原子操作（高优先级）

文件: Controllers/System/AuthController.cs

问题：TryGetValue + Set 不是原子的，并发请求可能突破限制。

修复：使用 INCR 原子操作或在数据库层面做限制。简单方案：用 Interlocked 或改用 Redis。如果当前没有 Redis，用数据库计数：

```csharp
// 改用数据库操作或 Interlocked
var ipKey = $"rate:register:ip:{ip}";
_locker.Wait();
try
{
    if (_cache.TryGetValue(ipKey, out int ipCount) && ipCount >= 5)
        return ApiResponse.Error("操作太频繁，请稍后再试", 429);
    _cache.Set(ipKey, ipCount + 1, TimeSpan.FromHours(1));
}
finally { _locker.Release(); }
```

或者更简单的方案：用 SemaphoreSlim 做简单的并发控制。

### 3. 重注册时检查用户名唯一性（高优先级）

文件: Controllers/System/AuthController.cs 中的重注册分支

问题：existingUser.Username = request.Username 直接赋值，没有检查新用户名是否已被其他用户占用。

修复：
```csharp
// 检查新用户名是否被其他用户占用
if (existingUser.Username != request.Username)
{
    var usernameTaken = await _db.TenantUsers
        .AnyAsync(u => u.Username == request.Username && u.Id != existingUser.Id);
    if (usernameTaken)
        return ApiResponse.Error("用户名已被占用", 422);
    existingUser.Username = request.Username;
}
```

### 4. 异步任务避免引用 HttpContext（高优先级）

文件: Controllers/System/AuthController.cs

问题：Fire-and-forget 任务中使用了 HttpContext.RequestServices，请求结束后 HttpContext 可能已释放。

修复：在主流程中先解析需要的服务，传入异步任务：

```csharp
// 在 async 方法开头解析服务
var notificationSender = HttpContext.RequestServices.GetRequiredService<INotificationSender>();

// 然后在 Task.Run 中使用解析好的服务
_ = Task.Run(async () =>
{
    try
    {
        await notificationSender.SendAsync(...);
    }
    catch { }
});
```

### 5. TenantCode 生成加唯一性保证（中优先级）

文件: Controllers/System/AuthController.cs

问题：并发注册可能产生重复 TenantCode。

修复：在生成 TenantCode 后检查唯一性，重复则重试：

```csharp
string tenantCode;
int maxRetries = 10;
for (int i = 0; i < maxRetries; i++)
{
    tenantCode = ... // 生成逻辑
    if (!await _db.Tenants.AnyAsync(t => t.TenantCode == tenantCode))
        break;
}
```

或者如果 TenantCode 字段有唯一索引，直接 catch UniqueConstraintException 重试。

### 6. 重注册清理所有关联数据（中优先级）

文件: Controllers/System/AuthController.cs 中的重注册分支

问题：只清理了门店/服务分类/服务项目，没清理员工、预约等关联数据。

修复：重注册时清理所有租户相关数据，或者更好的方案：只更新租户信息，不清理数据（因为重注册应该保留原有数据）。

建议：重注册只更新租户状态和基本信息，不删除门店和服务数据。

### 7. CreateDefaultServicesAsync 优化（中优先级）

文件: Controllers/System/AuthController.cs

问题：每个分类都调用 SaveChangesAsync，N+1 查询。

修复：先批量添加所有分类和项目，最后一次性 SaveChanges：

```csharp
var categories = new List<ServiceCategory>();
foreach (var catData in defaultServices)
{
    var category = new ServiceCategory { ... };
    categories.Add(category);
    _db.ServiceCategories.Add(category);
}

await _db.SaveChangesAsync(); // 一次性保存所有分类，获取ID

foreach (var cat in categories)
{
    // 根据 cat 对应的 catData 添加服务项目
    foreach (var item in catData.Items)
    {
        _db.ServiceItems.Add(new ServiceItem { CategoryId = cat.Id, ... });
    }
}

await _db.SaveChangesAsync(); // 一次性保存所有服务项目
```

### 8. 使用枚举验证行业类型（低优先级）

文件: Controllers/System/AuthController.cs

修复：
```csharp
if (!Enum.IsDefined(typeof(IndustryType), request.IndustryType))
    return ApiResponse.Error("无效的行业类型", 422);
```

GetDefaultServicesByIndustry 方法的 switch 改用枚举值：

```csharp
return (IndustryType)request.IndustryType switch
{
    IndustryType.BeautyHair => new() { ... },
    IndustryType.Education => new() { ... },
    ...
};
```

## 重要注意事项

- 不要删除任何现有功能
- 保持代码风格一致
- 构建必须通过：dotnet build
- 修改后运行测试验证
- 不写注释，除非 WHY 不显而易见

完成后告诉我修改了哪些文件，以及 dotnet build 是否通过。
