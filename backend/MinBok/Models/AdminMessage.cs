using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("sys_admin_message")]
public class AdminMessage : ISnowflakeEntity
{
    [Key]
    public long Id { get; set; }

    public long AdminId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Content { get; set; }

    /// <summary>0=未读, 1=已读</summary>
    public byte IsRead { get; set; }

    [MaxLength(50)]
    public string? BizType { get; set; }

    public long? BizId { get; set; }

    public DateTime CreatedAt { get; set; } = ChinaTime.Now;
}