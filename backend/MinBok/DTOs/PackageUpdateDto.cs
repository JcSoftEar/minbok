using System.ComponentModel.DataAnnotations;

namespace MinBok.DTOs;

public class PackageUpdateDto
{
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
}
