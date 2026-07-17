using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("sys_tenant_info")]
public class Tenant : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    [Required, MaxLength(100)]
    public string TenantName { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string TenantCode { get; set; } = "00001";

    [Required, MaxLength(50)]
    public string ContactName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ContactPhone { get; set; } = string.Empty;

    public long PackageId { get; set; }

    public DateTime? PackageExpireTime { get; set; }

    public byte IndustryType { get; set; } = 1;

    public bool IsCustomConfig { get; set; }

    public int MonthOrderLimit { get; set; }

    public int StaffLimit { get; set; }

    public int StoreLimit { get; set; }

    public int SmsBalance { get; set; }

    public bool HasSchedule { get; set; }

    public bool HasMember { get; set; }

    public bool HasCard { get; set; }

    public bool HasMarketing { get; set; }

    public bool HasReport { get; set; }

    public bool HasMultiStore { get; set; }

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }

    // IMultiTenantEntity — tenant owns itself
    public long TenantId { get; set; }
}
