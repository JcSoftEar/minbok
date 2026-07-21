namespace MinBok.Services.Notification;

public class SmsSender : INotificationSender
{
    private readonly ILogger<SmsSender> _logger;

    public SmsSender(ILogger<SmsSender> logger)
    {
        _logger = logger;
    }

    public byte Channel => 1;

    public Task<SendResult> SendAsync(NotificationMessage message)
    {
        // TODO: Integrate with actual SMS provider (e.g. Aliyun SMS, Tencent Cloud SMS)
        _logger.LogInformation("[SMS] To={To}, Body={Body}", message.To, message.Body);
        return Task.FromResult(new SendResult { Success = true });
    }
}