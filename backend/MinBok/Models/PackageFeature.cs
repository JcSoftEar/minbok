using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_package_feature")]
public class PackageFeature : ISnowflakeEntity
{
    [Key]
    public long Id { get; set; }

    public long PackageId { get; set; }

    [Required, MaxLength(50)]
    public string FeatureCode { get; set; } = string.Empty;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}