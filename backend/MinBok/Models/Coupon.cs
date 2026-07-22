using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_coupon")]
public class Coupon : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>manjian=满减券 zhekou=折扣券 daijin=代金券</summary>
    [Required, MaxLength(20)]
    public string CouponType { get; set; } = "manjian";

    /// <summary>面额/折扣值</summary>
    public decimal Amount { get; set; }

    /// <summary>使用门槛（满多少可用，0=无门槛）</summary>
    public decimal Threshold { get; set; }

    /// <summary>有效期类型 0=固定日期 1=领取后N天</summary>
    public byte ExpiryType { get; set; }

    /// <summary>固定开始日期</summary>
    public DateTime? StartDate { get; set; }

    /// <summary>固定结束日期</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>领取后有效天数</summary>
    public int? ValidDays { get; set; }

    /// <summary>每人限领数量</summary>
    public int LimitPerUser { get; set; } = 1;

    /// <summary>发放总数</summary>
    public int TotalCount { get; set; } = 100;

    /// <summary>已领取数</summary>
    public int ReceivedCount { get; set; }

    /// <summary>已使用数</summary>
    public int UsedCount { get; set; }

    /// <summary>适用范围 all=全部服务 custom=指定服务</summary>
    [MaxLength(20)]
    public string? Scope { get; set; } = "all";

    /// <summary>使用说明</summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}