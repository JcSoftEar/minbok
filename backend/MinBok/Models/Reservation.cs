using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_reservation")]
public class Reservation : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long StoreId { get; set; }

    public long? CustomerId { get; set; }

    [Required, MaxLength(50)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string CustomerPhone { get; set; } = string.Empty;

    /// <summary>0=待确认 1=已确认 2=已上门 3=已完成 4=已取消</summary>
    public byte Status { get; set; }

    /// <summary>预约日期</summary>
    public DateTime AppointmentDate { get; set; }

    public decimal TotalPrice { get; set; }

    public int TotalDuration { get; set; }

    [MaxLength(200)]
    public string? CancelReason { get; set; }

    /// <summary>customer=客户取消 merchant=商家取消</summary>
    [MaxLength(20)]
    public string? CancelBy { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }

    public DateTime? ConfirmTime { get; set; }

    public DateTime? ArriveTime { get; set; }

    public DateTime? CompleteTime { get; set; }

    public DateTime? CancelTime { get; set; }

    /// <summary>预约项目明细</summary>
    public ICollection<ReservationItem>? ReservationItems { get; set; }

    /// <summary>是否已发送微信提醒</summary>
    public bool ReminderSent { get; set; }
}
