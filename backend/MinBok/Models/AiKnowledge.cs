using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_ai_knowledge")]
public class AiKnowledge : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }
    public long TenantId { get; set; }

    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Content { get; set; } = string.Empty;

    public byte Status { get; set; } = 1;
    public int Sort { get; set; } = 0;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateTime { get; set; }
}