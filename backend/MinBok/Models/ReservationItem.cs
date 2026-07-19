using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_reservation_item")]
public class ReservationItem : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long ReservationId { get; set; }

    public long ServiceItemId { get; set; }

    public long? StaffId { get; set; }

    /// <summary>开始时间 HH:mm</summary>
    [Required, MaxLength(5)]
    public string StartTime { get; set; } = string.Empty;

    /// <summary>结束时间 HH:mm</summary>
    [Required, MaxLength(5)]
    public string EndTime { get; set; } = string.Empty;

    public decimal Price { get; set; }

    /// <summary>时长（分钟）</summary>
    public int Duration { get; set; }

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}
