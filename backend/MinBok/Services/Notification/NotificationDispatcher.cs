using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MinBok.Common;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services.Notification;

public class NotificationDispatcher
{
    private readonly IEnumerable<INotificationSender> _senders;
    private readonly AppDbContext _db;
    private readonly NotificationSettings _settings;
    private readonly ILogger<NotificationDispatcher> _logger;

    public NotificationDispatcher(
        IEnumerable<INotificationSender> senders,
        AppDbContext db,
        IOptions<NotificationSettings> settings,
        ILogger<NotificationDispatcher> logger)
    {
        _senders = senders;
        _db = db;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task DispatchAsync(NotificationMessage message)
    {
        // Create notification record
        var notification = new TenantNotification
        {
            TenantId = message.TenantId,
            ApprovalId = message.ApprovalId,
            Channel = message.Channel,
            Content = message.Body,
            Status = 0,
            CreatedAt = ChinaTime.Now,
        };
        _db.TenantNotifications.Add(notification);
        await _db.SaveChangesAsync();

        // Find sender for this channel
        var sender = _senders.FirstOrDefault(s => s.Channel == message.Channel);
        if (sender == null)
        {
            _logger.LogWarning("No sender found for channel {Channel}", message.Channel);
            notification.Status = 2;
            notification.ErrorMsg = $"未找到渠道 {message.Channel} 的发送器";
            await _db.SaveChangesAsync();
            return;
        }

        // Send with retry
        for (int retry = 0; retry <= _settings.MaxRetryCount; retry++)
        {
            try
            {
                var result = await sender.SendAsync(message);
                if (result.Success)
                {
                    notification.Status = 1;
                    notification.RetryCount = (byte)retry;
                    notification.UpdatedAt = ChinaTime.Now;
                    await _db.SaveChangesAsync();
                    return;
                }

                notification.ErrorMsg = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "通知发送失败, Channel={Channel}, Retry={Retry}, To={To}",
                    message.Channel, retry, message.To);
                notification.ErrorMsg = ex.Message;
            }
        }

        notification.Status = 2;
        notification.RetryCount = 1;
        notification.UpdatedAt = ChinaTime.Now;
        await _db.SaveChangesAsync();
    }
}