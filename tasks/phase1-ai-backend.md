你在 MinBok 项目中工作。项目路径: F:/projects/企业后台/minbok/backend/MinBok

任务：实现 AI 功能的 Phase 1 后端基础。

## 需要做的事情：

### 1. 新增数据库模型（Models/ 目录）

创建以下4个模型文件：

**AiKnowledge.cs** - 知识库模型
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_ai_knowledge")]
public class AiKnowledge : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }
    public long TenantId { get; set; }
    
    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty;
    
    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    
    [Required, MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
    
    public byte Status { get; set; } = 1;
    public int Sort { get; set; } = 0;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateTime { get; set; }
}
```

**AiChatLog.cs** - 客服对话记录
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_ai_chat_log")]
public class AiChatLog : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }
    public long TenantId { get; set; }
    
    [Required, MaxLength(50)]
    public string SessionId { get; set; } = string.Empty;
    
    [Required, MaxLength(10)]
    public string Role { get; set; } = string.Empty;
    
    [Required, MaxLength(4000)]
    public string Content { get; set; } = string.Empty;
    
    public int TokensUsed { get; set; } = 0;
    
    [MaxLength(50)]
    public string? Model { get; set; }
    
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
```

**AiAssistantLog.cs** - 助手调用记录
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_ai_assistant_log")]
public class AiAssistantLog : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }
    public long TenantId { get; set; }
    public long UserId { get; set; }
    
    [Required, MaxLength(1000)]
    public string Query { get; set; } = string.Empty;
    
    [Required, MaxLength(4000)]
    public string Response { get; set; } = string.Empty;
    
    public int TokensUsed { get; set; } = 0;
    
    [MaxLength(50)]
    public string? Model { get; set; }
    
    [MaxLength(50)]
    public string? ActionType { get; set; }
    
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
```

**AiUsage.cs** - 额度使用统计
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_ai_usage")]
public class AiUsage : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }
    public long TenantId { get; set; }
    
    [Required, MaxLength(7)]
    public string YearMonth { get; set; } = string.Empty;
    
    public long ChatTokens { get; set; } = 0;
    public int ChatCount { get; set; } = 0;
    public long AssistantTokens { get; set; } = 0;
    public int AssistantCount { get; set; } = 0;
    
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateTime { get; set; }
}
```

### 2. 在 AppDbContext 中注册新模型

打开 Data/AppDbContext.cs，在 DbSet 属性区域添加：
```csharp
public DbSet<AiKnowledge> AiKnowledges { get; set; }
public DbSet<AiChatLog> AiChatLogs { get; set; }
public DbSet<AiAssistantLog> AiAssistantLogs { get; set; }
public DbSet<AiUsage> AiUsages { get; set; }
```

### 3. 创建 AI 提供商抽象层（新建 AI/ 目录）

**AI/IAiProvider.cs**
```csharp
namespace MinBok.AI;

public interface IAiProvider
{
    string Name { get; }
    Task<ChatCompletionResponse> ChatCompletionAsync(
        List<ChatMessage> messages,
        AiProviderConfig config,
        CancellationToken ct = default);
}

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class ChatCompletionResponse
{
    public string Content { get; set; } = string.Empty;
    public int TokensUsed { get; set; } = 0;
    public string Model { get; set; } = string.Empty;
}

public class AiProviderConfig
{
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int MaxTokens { get; set; } = 2000;
}
```

**AI/OpenAiProvider.cs**
```csharp
using System.Text;
using System.Text.Json;

namespace MinBok.AI;

public class OpenAiProvider : IAiProvider
{
    private readonly IHttpClientFactory _httpClientFactory;
    
    public string Name => "openai";
    
    public OpenAiProvider(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    
    public async Task<ChatCompletionResponse> ChatCompletionAsync(
        List<ChatMessage> messages,
        AiProviderConfig config,
        CancellationToken ct = default)
    {
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.ApiKey}");
        
        var requestBody = new
        {
            model = config.Model,
            messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToArray(),
            max_tokens = config.MaxTokens
        };
        
        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await client.PostAsync($"{config.BaseUrl}/chat/completions", content, ct);
        response.EnsureSuccessStatusCode();
        
        var responseJson = await response.Content.ReadAsStringAsync(ct);
        using var doc = JsonDocument.Parse(responseJson);
        
        var root = doc.RootElement;
        var choice = root.GetProperty("choices")[0].GetProperty("message");
        var usage = root.GetProperty("usage");
        
        return new ChatCompletionResponse
        {
            Content = choice.GetProperty("content").GetString() ?? string.Empty,
            TokensUsed = usage.GetProperty("total_tokens").GetInt32(),
            Model = config.Model
        };
    }
}
```

**AI/AiProviderFactory.cs**
```csharp
namespace MinBok.AI;

public class AiProviderFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<string, Type> _providers = new();
    
    public AiProviderFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _providers["openai"] = typeof(OpenAiProvider);
    }
    
    public IAiProvider GetProvider(string name)
    {
        if (!_providers.TryGetValue(name, out var type))
            throw new ArgumentException($"Unknown AI provider: {name}");
        
        return (IAiProvider)_serviceProvider.GetService(type)!;
    }
}
```

### 4. 创建额度服务（Services/Biz/AiUsageService.cs）

```csharp
using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class AiUsageService
{
    private readonly AppDbContext _db;
    
    public AiUsageService(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<AiUsage> GetCurrentUsageAsync(long tenantId)
    {
        var yearMonth = DateTime.UtcNow.ToString("yyyy-MM");
        var usage = await _db.AiUsages
            .FirstOrDefaultAsync(u => u.TenantId == tenantId && u.YearMonth == yearMonth);
        
        if (usage == null)
        {
            usage = new AiUsage
            {
                TenantId = tenantId,
                YearMonth = yearMonth,
                CreateTime = DateTime.UtcNow
            };
            _db.AiUsages.Add(usage);
            await _db.SaveChangesAsync();
        }
        
        return usage;
    }
    
    public async Task IncrementChatAsync(long tenantId, int tokens)
    {
        var usage = await GetCurrentUsageAsync(tenantId);
        usage.ChatCount++;
        usage.ChatTokens += tokens;
        usage.UpdateTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
    
    public async Task IncrementAssistantAsync(long tenantId, int tokens)
    {
        var usage = await GetCurrentUsageAsync(tenantId);
        usage.AssistantCount++;
        usage.AssistantTokens += tokens;
        usage.UpdateTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
    
    public async Task<bool> CheckChatQuotaAsync(long tenantId, int limit)
    {
        if (limit <= 0) return true;
        var usage = await GetCurrentUsageAsync(tenantId);
        return usage.ChatCount < limit;
    }
    
    public async Task<bool> CheckAssistantQuotaAsync(long tenantId, int limit)
    {
        if (limit <= 0) return true;
        var usage = await GetCurrentUsageAsync(tenantId);
        return usage.AssistantCount < limit;
    }
}
```

### 5. 更新 DataSeeder 添加新的 feature_toggle

打开 Data/DataSeeder.cs，找到 EnsureFeatureTogglesAsync 方法，在 seedFeatures 列表中添加：

```csharp
new FeatureToggle { Code = "ai_chat_bot", Name = "AI智能客服", Description = "7×24自动接待客户咨询，引导预约", Icon = "robot", Sort = 100 },
new FeatureToggle { Code = "ai_assistant", Name = "AI经营助手", Description = "自然语言查询经营数据，智能建议", Icon = "brain", Sort = 101 },
new FeatureToggle { Code = "wechat_official_account", Name = "公众号对接", Description = "租户自有公众号消息推送、菜单导流", Icon = "wechat", Sort = 102 },
```

### 6. 在 Program.cs 注册新服务

找到服务注册区域，添加：
```csharp
builder.Services.AddScoped<MinBok.Services.Biz.AiUsageService>();
builder.Services.AddScoped<MinBok.AI.AiProviderFactory>();
builder.Services.AddSingleton<MinBok.AI.OpenAiProvider>();
builder.Services.AddHttpClient();
```

### 7. 生成 EF Core 迁移

```bash
cd F:/projects/企业后台/minbok/backend/MinBok
dotnet ef migrations add AddAiTables
```

## 注意事项：
- 所有模型实现 ISnowflakeEntity 和 IMultiTenantEntity
- 表名前缀 tenant_
- ID 用 long（Snowflake）
- 字符串用 Required + MaxLength
- DateTime 用 UTC
- 不写注释，除非 WHY 不显而易见

完成后告诉我创建了哪些文件，迁移是否成功。
