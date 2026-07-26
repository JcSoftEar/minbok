using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_ai_usage")]
public class AiUsage : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }
    public long TenantId { get; set; }

    [Required, MaxLength(7)]
    public string YearMonth { get; set; } = string.Empty;

    public long ChatTokens { get; set; } = 0;
    public int ChatCount { get; set; } = 0;
    public long AssistantTokens { get; set; } = 0;
    public int AssistantCount { get; set; } = 0;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateTime { get; set; }
}