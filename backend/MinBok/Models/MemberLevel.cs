using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_member_level")]
public class MemberLevel : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public int Sort { get; set; }

    public long MinPoints { get; set; }

    public decimal Discount { get; set; } = 1.00m;

    public long GiftPoints { get; set; }

    [MaxLength(200)]
    public string? Remark { get; set; }

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}
