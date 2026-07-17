using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("sys_tenant_role_permission")]
public class TenantRolePermission : ISnowflakeEntity
{
    [Key]
    public long Id { get; set; }

    public long RoleId { get; set; }

    [Required, MaxLength(100)]
    public string PermissionCode { get; set; } = string.Empty;
}
