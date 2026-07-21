namespace MinBok.Services.Notification;

public class NotificationMessage
{
    public string To { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public byte Channel { get; set; } // 1=短信, 2=邮件, 3=站内信, 4=钉钉Webhook
    public long TenantId { get; set; }
    public long ApprovalId { get; set; }
}

public class SendResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}

public interface INotificationSender
{
    byte Channel { get; }
    Task<SendResult> SendAsync(NotificationMessage message);
}

public class NotificationSettings
{
    public int MaxRetryCount { get; set; } = 1;
}