using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_ai_assistant_log")]
public class AiAssistantLog : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }
    public long TenantId { get; set; }
    public long UserId { get; set; }

    [Required, MaxLength(1000)]
    public string Query { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Response { get; set; } = string.Empty;

    public int TokensUsed { get; set; } = 0;

    [MaxLength(50)]
    public string? Model { get; set; }

    [MaxLength(50)]
    public string? ActionType { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}