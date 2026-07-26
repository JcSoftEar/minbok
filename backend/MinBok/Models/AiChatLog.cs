using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_ai_chat_log")]
public class AiChatLog : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }
    public long TenantId { get; set; }

    [Required, MaxLength(50)]
    public string SessionId { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string Role { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Content { get; set; } = string.Empty;

    public int TokensUsed { get; set; } = 0;

    [MaxLength(50)]
    public string? Model { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}