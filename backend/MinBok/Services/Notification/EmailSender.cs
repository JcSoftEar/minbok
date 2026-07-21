namespace MinBok.Services.Notification;

public class EmailSender : INotificationSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }

    public byte Channel => 2;

    public Task<SendResult> SendAsync(NotificationMessage message)
    {
        // TODO: Integrate with actual email provider (e.g. SMTP, SendGrid)
        _logger.LogInformation("[Email] To={To}, Title={Title}, Body={Body}",
            message.To, message.Title, message.Body);
        return Task.FromResult(new SendResult { Success = true });
    }
}