using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_staff_shift")]
public class StaffShift : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long StaffId { get; set; }

    public long ShiftId { get; set; }

    public DateTime WorkDate { get; set; }

    /// <summary>0=正常 1=请假 2=调休 3=其他</summary>
    public byte Status { get; set; } = 0;

    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}