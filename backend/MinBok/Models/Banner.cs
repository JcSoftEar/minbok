using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_banner")]
public class Banner : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    /// <summary>可空，指定门店；null 表示全部门店</summary>
    public long? StoreId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Subtitle { get; set; }

    /// <summary>图片 URL（Type=1 图文类型时必填）</summary>
    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(500)]
    public string? Link { get; set; }

    /// <summary>0=纯文字, 1=图文</summary>
    public byte Type { get; set; } = 0;

    public int Sort { get; set; } = 0;

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}