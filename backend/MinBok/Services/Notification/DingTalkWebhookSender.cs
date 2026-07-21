using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MinBok.Data;

namespace MinBok.Services.Notification;

public class DingTalkWebhookSender : INotificationSender
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _db;
    private readonly ILogger<DingTalkWebhookSender> _logger;

    public DingTalkWebhookSender(HttpClient httpClient, AppDbContext db, ILogger<DingTalkWebhookSender> logger)
    {
        _httpClient = httpClient;
        _db = db;
        _logger = logger;
    }

    public byte Channel => 4;

    public async Task<SendResult> SendAsync(NotificationMessage message)
    {
        var webhookUrl = await _db.Configs
            .Where(c => c.ConfigKey == "dingtalk_webhook_url")
            .Select(c => c.ConfigValue)
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(webhookUrl))
            return new SendResult { Success = false, ErrorMessage = "钉钉Webhook未配置" };

        var enabled = await _db.Configs
            .Where(c => c.ConfigKey == "dingtalk_webhook_enabled")
            .Select(c => c.ConfigValue)
            .FirstOrDefaultAsync();

        if (enabled != "true")
            return new SendResult { Success = false, ErrorMessage = "钉钉Webhook未启用" };

        var payload = new
        {
            msgtype = "markdown",
            markdown = new
            {
                title = message.Title,
                text = message.Body,
            },
        };

        try
        {
            var json = JsonSerializer.Serialize(payload);
            var response = await _httpClient.PostAsync(
                webhookUrl,
                new StringContent(json, Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return new SendResult { Success = false, ErrorMessage = error };
            }

            return new SendResult { Success = true };
        }
        catch (Exception ex)
        {
            return new SendResult { Success = false, ErrorMessage = ex.Message };
        }
    }
}