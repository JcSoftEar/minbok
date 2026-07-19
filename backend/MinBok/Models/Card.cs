using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_card")]
public class Card : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long MemberId { get; set; }

    [Required, MaxLength(50)]
    public string CardNo { get; set; } = string.Empty;

    public byte CardType { get; set; }

    public decimal Balance { get; set; }

    public int RemainCount { get; set; }

    public decimal? InitialBalance { get; set; }

    public int? InitialCount { get; set; }

    public decimal Discount { get; set; } = 1.00m;

    public byte Status { get; set; } = 1;

    public DateTime? ExpireTime { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }

    public DateTime? LastUseTime { get; set; }
}
