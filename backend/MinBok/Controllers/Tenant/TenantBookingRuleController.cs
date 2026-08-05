using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Attributes;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Controllers.Tenant;

/// <summary>
/// 租户预约规则管理（按门店 + 星期几设定可预约状态与时间段）
/// </summary>
[ApiController]
[Route("api/v1/tenant/booking-rule")]
[Authorize]
public class TenantBookingRuleController : ControllerBase
{
    private readonly AppDbContext _db;

    public TenantBookingRuleController(AppDbContext db)
    {
        _db = db;
    }

    private long GetTenantId() =>
        long.Parse(User.FindFirstValue("tenant_id")!);

    /// <summary>
    /// 获取指定门店的预约规则（返回 7 天，缺失天用默认值填充）
    /// </summary>
    [HttpGet]
    [TenantPermission("booking_rule:view")]
    public async Task<ApiResponse> GetList([FromQuery] long storeId)
    {
        var tenantId = GetTenantId();

        // 校验门店归属
        var store = await _db.Stores.FirstOrDefaultAsync(s => s.Id == storeId && s.TenantId == tenantId);
        if (store == null)
            return ApiResponse.Error("门店不存在", 404);

        var rules = await _db.BookingRules
            .Where(r => r.TenantId == tenantId && r.StoreId == storeId)
            .ToListAsync();

        // 补齐 7 天，默认可用 + 空时间段（表示使用门店营业时间）
        var result = new List<object>();
        for (byte day = 1; day <= 7; day++)
        {
            var rule = rules.FirstOrDefault(r => r.Weekday == day);
            result.Add(new
            {
                weekday = day,
                isAvailable = rule?.IsAvailable ?? true,
                timeSlots = ParseTimeSlots(rule?.TimeSlots),
                // 标识是否为默认值（未配置）
                configured = rule != null
            });
        }

        return ApiResponse.Success(new
        {
            storeId,
            storeName = store.StoreName,
            businessHours = store.BusinessHours,
            rules = result
        });
    }

    /// <summary>
    /// 批量保存门店的预约规则（覆盖写入）
    /// </summary>
    [HttpPut]
    [TenantPermission("booking_rule:edit")]
    public async Task<ApiResponse> Save([FromBody] SaveBookingRuleRequest request)
    {
        var tenantId = GetTenantId();

        // 校验门店归属
        var store = await _db.Stores.FirstOrDefaultAsync(s => s.Id == request.StoreId && s.TenantId == tenantId);
        if (store == null)
            return ApiResponse.Error("门店不存在", 400);

        // 校验数据
        if (request.Rules.Count == 0)
            return ApiResponse.Error("规则不能为空", 400);

        foreach (var r in request.Rules)
        {
            if (r.Weekday < 1 || r.Weekday > 7)
                return ApiResponse.Error($"星期值无效：{r.Weekday}", 400);

            foreach (var slot in r.TimeSlots)
            {
                if (!TimeOnly.TryParse(slot.Start, out _) || !TimeOnly.TryParse(slot.End, out _))
                    return ApiResponse.Error($"时间格式错误：{slot.Start}-{slot.End}", 400);

                if (string.Compare(slot.Start, slot.End) >= 0)
                    return ApiResponse.Error($"开始时间必须早于结束时间：{slot.Start}-{slot.End}", 400);
            }
        }

        // 加载现有规则
        var existing = await _db.BookingRules
            .Where(r => r.TenantId == tenantId && r.StoreId == request.StoreId)
            .ToListAsync();

        var existingDict = existing.ToDictionary(r => r.Weekday);

        foreach (var reqRule in request.Rules)
        {
            var slotsJson = global::System.Text.Json.JsonSerializer.Serialize(
                reqRule.TimeSlots.Select(s => new[] { s.Start, s.End }).ToList());

            if (existingDict.TryGetValue(reqRule.Weekday, out var rule))
            {
                rule.IsAvailable = reqRule.IsAvailable;
                rule.TimeSlots = slotsJson;
                rule.UpdateTime = ChinaTime.Now;
            }
            else
            {
                _db.BookingRules.Add(new BookingRule
                {
                    TenantId = tenantId,
                    StoreId = request.StoreId,
                    Weekday = reqRule.Weekday,
                    IsAvailable = reqRule.IsAvailable,
                    TimeSlots = slotsJson,
                    CreateTime = ChinaTime.Now
                });
            }
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "保存成功");
    }

    private static List<string[]> ParseTimeSlots(string? json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "[]")
            return new List<string[]>();

        try
        {
            var list = global::System.Text.Json.JsonSerializer.Deserialize<List<string[]>>(json!);
            return list ?? new List<string[]>();
        }
        catch
        {
            return new List<string[]>();
        }
    }
}

public class SaveBookingRuleRequest
{
    [Required]
    public long StoreId { get; set; }

    public List<SaveBookingRuleItem> Rules { get; set; } = new();
}

public class SaveBookingRuleItem
{
    public byte Weekday { get; set; }
    public bool IsAvailable { get; set; }
    public List<BookingTimeSlot> TimeSlots { get; set; } = new();
}

public class BookingTimeSlot
{
    [Required, MaxLength(8)]
    public string Start { get; set; } = string.Empty;

    [Required, MaxLength(8)]
    public string End { get; set; } = string.Empty;
}
