using System.ComponentModel.DataAnnotations;

namespace MinBok.DTOs;

public class PackageUpdateDto
{
    [Range(0, double.MaxValue, ErrorMessage = "价格不能为负数")]
    public decimal Price { get; set; }

    [Range(-1, int.MaxValue, ErrorMessage = "最大员工数不能为负数（-1表示无限制）")]
    public int MaxStaff { get; set; } = 10;

    [Range(-1, int.MaxValue, ErrorMessage = "最大门店数不能为负数（-1表示无限制）")]
    public int MaxStores { get; set; } = 1;

    [Range(-1, int.MaxValue, ErrorMessage = "最大服务数不能为负数（-1表示无限制）")]
    public int MaxServices { get; set; } = 10;

    [Range(-1, int.MaxValue, ErrorMessage = "最大管理员数不能为负数（-1表示无限制）")]
    public int MaxAdminUsers { get; set; } = 1;

    [Range(-1, int.MaxValue, ErrorMessage = "日最大预约数不能为负数（-1表示无限制）")]
    public int MaxDailyReservations { get; set; } = 100;

    [Range(1, 3650, ErrorMessage = "数据保留天数必须在 1-3650 之间")]
    public int DataRetentionDays { get; set; } = 90;

    [MaxLength(500)]
    public string? Features { get; set; }

    [MaxLength(200)]
    public string? Description { get; set; }
}
