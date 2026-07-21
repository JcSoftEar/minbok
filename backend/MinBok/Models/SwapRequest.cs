using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_swap_request")]
public class SwapRequest : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long ApplicantId { get; set; }

    public long ApplicantShiftId { get; set; }

    public DateTime ApplicantDate { get; set; }

    public long? TargetId { get; set; }

    public long? TargetShiftId { get; set; }

    public DateTime? TargetDate { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }

    /// <summary>0=待审批 1=已批准 2=已拒绝</summary>
    public byte Status { get; set; } = 0;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}