using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_schedule_shift")]
public class ScheduleShift : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>morning=早班 afternoon=中班 evening=晚班 custom=自定义</summary>
    [Required, MaxLength(20)]
    public string ShiftType { get; set; } = "custom";

    [Required, MaxLength(5)]
    public string StartTime { get; set; } = "09:00";

    [Required, MaxLength(5)]
    public string EndTime { get; set; } = "18:00";

    [MaxLength(200)]
    public string? Color { get; set; }

    public int Sort { get; set; } = 0;

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}