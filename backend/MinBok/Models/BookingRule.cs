using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

/// <summary>
/// 预约规则（按门店 + 星期几设定可预约状态与时间段）
/// </summary>
[Table("biz_booking_rule")]
public class BookingRule : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long StoreId { get; set; }

    /// <summary>
    /// 星期几：1=周一 ... 7=周日
    /// </summary>
    public byte Weekday { get; set; }

    /// <summary>
    /// 当天是否可预约
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// 可预约时间段 JSON，形如 [["09:00","12:00"],["14:00","18:00"]]。
    /// 空数组表示不限制（使用门店营业时间）。
    /// </summary>
    [Required, MaxLength(500)]
    public string TimeSlots { get; set; } = "[]";

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}
