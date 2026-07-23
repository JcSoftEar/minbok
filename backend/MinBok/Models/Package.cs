using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("sys_package")]
public class Package
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    public PackageLevel Level { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int MaxStaff { get; set; } = 10;

    public int MaxStores { get; set; } = 1;

    public int MaxServices { get; set; } = 10;

    public int MaxAdminUsers { get; set; } = 1;

    public int MaxDailyReservations { get; set; } = 100;

    public int DataRetentionDays { get; set; } = 90;

    [MaxLength(500)]
    public string? Features { get; set; }

    [MaxLength(200)]
    public string? Description { get; set; }

    public DateTime CreateTime { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateTime { get; set; }
}
