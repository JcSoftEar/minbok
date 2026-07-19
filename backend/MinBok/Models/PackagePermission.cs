using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_package_permission")]
public class PackagePermission : ISnowflakeEntity
{
    [Key]
    public long Id { get; set; }

    public long PackageId { get; set; }

    [Required, MaxLength(100)]
    public string PermissionCode { get; set; } = string.Empty;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}
