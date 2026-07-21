using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_tenant_approval")]
public class TenantApprovalRecord : ISnowflakeEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    /// <summary>1=通过, 2=驳回</summary>
    public byte Action { get; set; }

    public long OperatorId { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; } = ChinaTime.Now;
}