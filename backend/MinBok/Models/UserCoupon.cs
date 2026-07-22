using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("biz_user_coupon")]
public class UserCoupon : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long CouponId { get; set; }

    public long CustomerId { get; set; }

    public DateTime ClaimTime { get; set; }

    public DateTime? UseTime { get; set; }

    /// <summary>0=未使用 1=已使用 2=已过期</summary>
    public byte Status { get; set; }

    public long? ReservationId { get; set; }
}