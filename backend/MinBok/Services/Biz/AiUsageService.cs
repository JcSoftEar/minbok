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