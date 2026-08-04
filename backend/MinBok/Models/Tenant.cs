using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_tenant")]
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

    /// <summary>预约端 H5 域名（用于生成扫码预约二维码），为空时使用默认部署域名</summary>
    [MaxLength(255)]
    public string? BookingDomain { get; set; }

    public sbyte Status { get; set; } = 0; // -1=已驳回, 0=待审, 1=已通过, 2=封禁

    public long? ApproverId { get; set; }

    public DateTime? ApprovalTime { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }

    // IMultiTenantEntity — tenant owns itself
    public long TenantId { get; set; }
}
