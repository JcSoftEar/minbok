using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_staff_schedule")]
public class StaffSchedule : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long StoreId { get; set; }

    public long StaffId { get; set; }

    /// <summary>排班类型 0=每周重复 1=指定日期</summary>
    public byte DateType { get; set; }

    /// <summary>周几（DateType=0时有效）：0=周日 1=周一 … 6=周六</summary>
    public int? DayOfWeek { get; set; }

    /// <summary>指定日期（DateType=1时有效）</summary>
    public DateTime? SpecificDate { get; set; }

    /// <summary>开始时间 HH:mm</summary>
    [Required, MaxLength(5)]
    public string StartTime { get; set; } = "09:00";

    /// <summary>结束时间 HH:mm</summary>
    [Required, MaxLength(5)]
    public string EndTime { get; set; } = "18:00";

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}
