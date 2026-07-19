using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("tenant_store_service_item")]
public class StoreServiceItem : ISnowflakeEntity, IMultiTenantEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long StoreId { get; set; }

    public long ServiceItemId { get; set; }

    public decimal? Price { get; set; }

    public int? Duration { get; set; }

    public byte Status { get; set; } = 1;

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}
