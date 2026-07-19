using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_role_permission")]
public class TenantRolePermission : ISnowflakeEntity
{
    [Key]
    public long Id { get; set; }

    public long RoleId { get; set; }

    public long TenantId { get; set; }

    [Required, MaxLength(100)]
    public string PermissionCode { get; set; } = string.Empty;
}
