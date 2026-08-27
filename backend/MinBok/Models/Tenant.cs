using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_tenant")]
public class Tenant : ISnowflakeEntity, IMultiTenantEntity
{
    /// <summary>租户ID</summary>
    [Key]
    public long Id { get; set; }

    /// <summary>租户名称</summary>
    [Required, MaxLength(100)]
    public string TenantName { get; set; } = string.Empty;

    /// <summary>租户编码（5位数字，如 00001）</summary>
    [Required, MaxLength(10)]
    public string TenantCode { get; set; } = "00001";

    /// <summary>联系人姓名</summary>
    [Required, MaxLength(50)]
    public string ContactName { get; set; } = string.Empty;

    /// <summary>联系电话</summary>
    [Required, MaxLength(20)]
    public string ContactPhone { get; set; } = string.Empty;

    /// <summary>套餐ID（0=免费版）</summary>
    public long PackageId { get; set; }

    /// <summary>套餐到期时间</summary>
    public DateTime? PackageExpireTime { get; set; }

    /// <summary>行业类型（1=美容美发, 2=教育培训, 3=健身运动, 4=医疗诊所, 5=宠物服务, 6=摄影写真, 7=汽车服务, 8=家政保洁, 99=其他）</summary>
    public IndustryType IndustryType { get; set; } = IndustryType.BeautyHair;

    /// <summary>是否已自定义配置（区别于套餐默认值）</summary>
    public bool IsCustomConfig { get; set; }

    /// <summary>月订单上限（0=不限）</summary>
    public int MonthOrderLimit { get; set; }

    /// <summary>员工上限（0=不限）</summary>
    public int StaffLimit { get; set; }

    /// <summary>门店上限（0=不限）</summary>
    public int StoreLimit { get; set; }

    /// <summary>短信余额</summary>
    public int SmsBalance { get; set; }

    /// <summary>预约端H5域名（用于生成扫码预约二维码），为空时使用默认部署域名</summary>
    [MaxLength(255)]
    public string? BookingDomain { get; set; }

    /// <summary>C端主题模板（emerald/blue/coral/violet）</summary>
    [MaxLength(50)]
    public string? Theme { get; set; }

    /// <summary>状态（-1=已驳回, 0=待审, 1=已通过, 2=封禁）</summary>
    public sbyte Status { get; set; } = 0;

    /// <summary>审批人ID</summary>
    public long? ApproverId { get; set; }

    /// <summary>审批时间</summary>
    public DateTime? ApprovalTime { get; set; }

    /// <summary>创建时间</summary>
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    /// <summary>更新时间</summary>
    public DateTime? UpdateTime { get; set; }

    /// <summary>租户自身ID（IMultiTenantEntity实现）</summary>
    public long TenantId { get; set; }
}
