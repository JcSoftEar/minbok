任务：优化注册流程 — 增加门店信息 + 行业类型 + 自动创建默认服务分类

项目路径: /f/projects/企业后台/minbok/backend/MinBok

## 背景

当前注册只收集账号信息（用户名/姓名/手机/密码），注册后系统是空壳。需要在注册时同时收集门店信息和行业类型，让系统注册即可用。

## 需要做的事情

### 1. 定义行业类型枚举

在 Common/ 或 Models/ 目录下创建 IndustryType 枚举：

```csharp
namespace MinBok.Common;

public enum IndustryType : byte
{
    BeautyHair = 1,        // 美容美发
    Education = 2,         // 教育培训
    Fitness = 3,           // 健身运动
    Medical = 4,           // 医疗诊所
    PetService = 5,        // 宠物服务
    Photography = 6,       // 摄影写真
    AutoService = 7,       // 汽车服务
    Housekeeping = 8,      // 家政保洁
    Other = 9              // 其他行业
}
```

### 2. 更新 RegisterRequest DTO

文件: DTOs/ApiResponse.cs 中的 RegisterRequest 类

增加字段：
```csharp
[Required(ErrorMessage = "行业类型不能为空")]
public byte IndustryType { get; set; } = 9;

[StringLength(100, MinimumLength = 1, ErrorMessage = "门店名称不能为空")]
public string StoreName { get; set; } = string.Empty;

[StringLength(200)]
public string? StoreAddress { get; set; }

[StringLength(20)]
public string? StorePhone { get; set; }

[StringLength(50)]
public string? BusinessHours { get; set; }
```

### 3. 更新注册逻辑

文件: Services/System/AuthService.cs 中的 Register 方法

在创建租户和用户之后，增加：

**3a. 创建默认门店**
```csharp
var store = new Store
{
    TenantId = tenant.Id,
    StoreName = request.StoreName,
    ContactName = request.ContactName,
    ContactPhone = request.StorePhone ?? request.Phone,
    Address = request.StoreAddress,
    BusinessHours = request.BusinessHours ?? "09:00-21:00",
    Status = 1
};
_db.Stores.Add(store);
```

**3b. 根据行业类型创建默认服务分类和项目**

```csharp
var defaultServices = GetDefaultServicesByIndustry(request.IndustryType);
foreach (var cat in defaultServices)
{
    var category = new ServiceCategory
    {
        TenantId = tenant.Id,
        Name = cat.Name,
        Sort = cat.Sort
    };
    _db.ServiceCategories.Add(category);
    await _db.SaveChangesAsync(); // 获取category.Id
    
    foreach (var item in cat.Items)
    {
        _db.ServiceItems.Add(new ServiceItem
        {
            TenantId = tenant.Id,
            CategoryId = category.Id,
            Name = item.Name,
            Duration = item.Duration,
            Price = item.Price,
            Status = 1
        });
    }
}
```

**3c. 默认服务分类数据**

```csharp
private static List<(string Name, int Sort, List<(string Name, int Duration, decimal Price)> Items)>
    GetDefaultServicesByIndustry(byte industryType)
{
    return industryType switch
    {
        1 => new() // 美容美发
        {
            ("剪发", 1, new() { ("普通剪发", 30, 38), ("精剪", 45, 68) }),
            ("烫发", 2, new() { ("冷烫", 120, 168), ("热烫", 150, 268) }),
            ("染发", 3, new() { ("普通染发", 90, 128), ("挑染", 120, 198) }),
            ("护理", 4, new() { ("基础护理", 30, 58), ("深层护理", 60, 128) }),
            ("美容", 5, new() { ("面部清洁", 40, 88), ("补水保湿", 60, 158) })
        },
        2 => new() // 教育培训
        {
            ("一对一", 1, new() { ("一对一辅导", 60, 200) }),
            ("小班课", 2, new() { ("小班教学", 90, 80) }),
            ("兴趣班", 3, new() { ("兴趣课程", 120, 60) })
        },
        3 => new() // 健身运动
        {
            ("私教", 1, new() { ("私教课", 60, 300) }),
            ("团课", 2, new() { ("团课", 60, 50) }),
            ("体验", 3, new() { ("体验课", 30, 0) })
        },
        4 => new() // 医疗诊所
        {
            ("问诊", 1, new() { ("普通门诊", 15, 25), ("专家门诊", 20, 50) }),
            ("检查", 2, new() { ("常规检查", 30, 80) }),
            ("治疗", 3, new() { ("基础治疗", 30, 100) })
        },
        5 => new() // 宠物服务
        {
            ("美容", 1, new() { ("洗澡", 60, 80), ("造型", 90, 120) }),
            ("医疗", 2, new() { ("疫苗", 15, 80), ("体检", 30, 60) }),
            ("寄养", 3, new() { ("日托", 480, 50) })
        },
        6 => new() // 摄影写真
        {
            ("写真", 1, new() { ("个人写真", 120, 399) }),
            ("证件照", 2, new() { ("证件照", 20, 30) }),
            ("合影", 3, new() { ("合影", 30, 80) })
        },
        7 => new() // 汽车服务
        {
            ("洗车", 1, new() { ("普通洗车", 20, 30), ("精洗", 40, 60) }),
            ("保养", 2, new() { ("小保养", 60, 200) }),
            ("维修", 3, new() { ("故障检测", 30, 50) })
        },
        8 => new() // 家政保洁
        {
            ("日常保洁", 1, new() { ("日常保洁", 120, 80) }),
            ("深度清洁", 2, new() { ("深度清洁", 180, 150) }),
            ("维修", 3, new() { ("上门维修", 60, 50) })
        },
        _ => new() // 其他行业 - 不预设
        {
            ("默认服务", 1, new() { ("咨询服务", 30, 0) })
        }
    };
}
```

### 4. 更新注册验证

在 Register 方法中增加验证：
```csharp
if (string.IsNullOrWhiteSpace(request.StoreName) || request.StoreName.Length < 2 || request.StoreName.Length > 50)
    return ApiResponse.Error("门店名称长度 2-50 个字符", 422);
```

### 5. 更新返回信息

注册成功后返回门店信息：
```csharp
return ApiResponse.Success(new RegisterPendingResponse
{
    Status = "pending",
    Message = "注册申请已提交，请等待审核结果通知",
    TenantName = request.StoreName,
    ContactName = request.RealName,
    ContactPhone = request.Phone,
}, "注册申请已提交");
```

### 6. 更新租户审批页面展示

审批时能看到门店名称和行业类型。这需要前端配合，后端先确保数据正确返回。

## 注意事项

- Store 模型已有 IMultiTenantEntity，会自动关联 TenantId
- ServiceCategory 和 ServiceItem 也已有 TenantId 字段
- 行业类型存在 Tenant.IndustryType 字段（已存在，byte类型）
- 不要手动操作数据库，所有变更通过 EF Core migration
- 注册时不需要生成迁移，因为模型字段已存在
- 代码风格与现有代码保持一致，不写注释

完成后告诉我修改了哪些文件，以及注册+登录测试是否通过。
