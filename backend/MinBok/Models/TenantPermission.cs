using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_tenant_permission")]
public class TenantPermission : ISnowflakeEntity
{
    [Key]
    public long Id { get; set; }

    public long ParentId { get; set; } = 0;

    [Required, MaxLength(100)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public byte Type { get; set; }

    [Required, MaxLength(50)]
    public string Module { get; set; } = string.Empty;

    /// <summary>
    /// 关联的功能模块编码（如 feature:booking），为空则不限制
    /// </summary>
    [MaxLength(50)]
    public string? FeatureCode { get; set; }

    [MaxLength(50)]
    public string? Action { get; set; }

    [MaxLength(200)]
    public string? Path { get; set; }

    [MaxLength(50)]
    public string? Icon { get; set; }

    public int Sort { get; set; } = 0;

    public byte Visible { get; set; } = 1;

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}
