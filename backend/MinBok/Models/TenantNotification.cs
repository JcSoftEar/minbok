using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MinBok.Common;

namespace MinBok.Models;

[Table("sys_tenant_notification")]
public class TenantNotification : ISnowflakeEntity
{
    [Key]
    public long Id { get; set; }

    public long TenantId { get; set; }

    public long ApprovalId { get; set; }

    /// <summary>1=短信, 2=邮件, 3=站内信, 4=钉钉Webhook</summary>
    public byte Channel { get; set; }

    [MaxLength(50)]
    public string? TemplateId { get; set; }

    public string? Content { get; set; }

    /// <summary>0=待发送, 1=成功, 2=失败, 3=重试中</summary>
    public byte Status { get; set; } = 0;

    public byte RetryCount { get; set; }

    [MaxLength(500)]
    public string? ErrorMsg { get; set; }

    public DateTime CreatedAt { get; set; } = ChinaTime.Now;

    public DateTime? UpdatedAt { get; set; }
}