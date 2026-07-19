using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_perm")]
public class TenantPerm : ISnowflakeEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    [Required, MaxLength(100)]
    public string PermissionCode { get; set; } = "";

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}