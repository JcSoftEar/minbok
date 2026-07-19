using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_member_transaction")]
public class MemberTransaction : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long MemberId { get; set; }

    public long? CardId { get; set; }

    public long? ReservationId { get; set; }

    public byte Type { get; set; }

    public decimal Amount { get; set; }

    public long Points { get; set; }

    public decimal BalanceBefore { get; set; }

    public decimal BalanceAfter { get; set; }

    public int CountBefore { get; set; }

    public int CountAfter { get; set; }

    public long? OperatorId { get; set; }

    [MaxLength(50)]
    public string? OperatorName { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
