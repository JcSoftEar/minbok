using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_customer")]
public class Customer : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Avatar { get; set; }

    /// <summary>性别 0=未知 1=男 2=女</summary>
    public byte? Gender { get; set; }

    /// <summary>微信 OpenId，预留对接微信小程序登录</summary>
    [MaxLength(64)]
    public string? OpenId { get; set; }

    [MaxLength(200)]
    public string? PasswordHash { get; set; }

    [MaxLength(200)]
    public string? Remark { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }

    public DateTime? LastLoginTime { get; set; }
}
