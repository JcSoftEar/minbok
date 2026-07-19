using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_member")]
public class Member : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long? CustomerId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Avatar { get; set; }

    public byte? Gender { get; set; }

    public int Level { get; set; } = 1;

    public long Points { get; set; }

    public decimal TotalRecharge { get; set; }

    public decimal TotalConsume { get; set; }

    public long TotalPoints { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }

    public DateTime? LastConsumeTime { get; set; }
}
