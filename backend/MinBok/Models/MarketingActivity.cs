using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_marketing_activity")]
public class MarketingActivity : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>manjian=满减活动 xinke=新客立减 huiyuan=会员专属 custom=自定义</summary>
    [Required, MaxLength(30)]
    public string ActivityType { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>活动规则（JSON）</summary>
    [MaxLength(2000)]
    public string? Rules { get; set; }

    /// <summary>0=草稿 1=进行中 2=已结束 3=已取消</summary>
    public byte Status { get; set; } = 0;

    /// <summary>参与人次</summary>
    public int ParticipantCount { get; set; }

    /// <summary>带动营收</summary>
    public decimal Revenue { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}