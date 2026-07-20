using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using MinBok.Common;

namespace MinBok.Services.Client;

public class WechatNotifyService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly IMemoryCache _cache;
    private readonly ILogger<WechatNotifyService> _logger;

    private static readonly SemaphoreSlim _tokenLock = new(1, 1);
    private const string TokenCacheKey = "WeChatAccessToken";

    public WechatNotifyService(
        HttpClient http,
        IConfiguration config,
        IMemoryCache cache,
        ILogger<WechatNotifyService> logger)
    {
        _http = http;
        _config = config;
        _cache = cache;
        _logger = logger;
    }

    private string AppId => _config["WeChat:MiniApp:AppId"] ?? "";
    private string AppSecret => _config["WeChat:MiniApp:AppSecret"] ?? "";

    /// <summary>
    /// 获取微信 access_token，IMemoryCache 缓存，双重检查锁，提前5分钟刷新
    /// </summary>
    public async Task<string?> GetAccessTokenAsync()
    {
        if (_cache.TryGetValue(TokenCacheKey, out string? token) && token != null)
            return token;

        await _tokenLock.WaitAsync();
        try
        {
            if (_cache.TryGetValue(TokenCacheKey, out string? recheckToken) && recheckToken != null)
                return recheckToken;

            var url = $"https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={AppId}&secret={AppSecret}";
            var response = await _http.GetFromJsonAsync<WeChatTokenResponse>(url);

            if (response == null || string.IsNullOrEmpty(response.AccessToken))
            {
                _logger.LogError("获取微信 access_token 失败: {ErrMsg}", response?.ErrMsg ?? "response is null");
                return null;
            }

            // 提前5分钟过期，避免边界情况
            var expireSeconds = Math.Max(response.ExpiresIn - 300, 60);
            _cache.Set(TokenCacheKey, response.AccessToken, TimeSpan.FromSeconds(expireSeconds));

            _logger.LogInformation("微信 access_token 刷新成功，有效期 {Expire}s", expireSeconds);
            return response.AccessToken;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取微信 access_token 异常");
            return null;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    /// <summary>
    /// jscode2session 换取 openid
    /// </summary>
    public async Task<string?> GetOpenIdByCodeAsync(string code)
    {
        try
        {
            var url = $"https://api.weixin.qq.com/sns/jscode2session?appid={AppId}&secret={AppSecret}&js_code={code}&grant_type=authorization_code";
            var response = await _http.GetFromJsonAsync<JsCode2SessionResponse>(url);

            if (response == null || !string.IsNullOrEmpty(response.ErrMsg))
            {
                _logger.LogError("jscode2session 失败: {ErrMsg}", response?.ErrMsg ?? "response is null");
                return null;
            }

            return response.OpenId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "jscode2session 异常");
            return null;
        }
    }

    /// <summary>
    /// 发送订阅消息（失败时等1秒重试1次）
    /// </summary>
    public async Task<bool> SendSubscribeMessageAsync(string openId, string templateId, Dictionary<string, object> data, string? page = null)
    {
        const int maxRetries = 2;
        for (var attempt = 1; attempt <= maxRetries; attempt++)
        {
            if (attempt > 1)
                await Task.Delay(1000);

            var result = await TrySendSubscribeMessageAsync(openId, templateId, data, page);
            if (result)
                return true;

            _logger.LogWarning("发送订阅消息失败(第{Attempt}次) openId={OpenId}", attempt, openId);
        }
        return false;
    }

    private async Task<bool> TrySendSubscribeMessageAsync(string openId, string templateId, Dictionary<string, object> data, string? page)
    {
        var accessToken = await GetAccessTokenAsync();
        if (string.IsNullOrEmpty(accessToken))
            return false;

        try
        {
            var payload = new
            {
                touser = openId,
                template_id = templateId,
                page,
                data,
                miniprogram_state = "formal"
            };

            var url = $"https://api.weixin.qq.com/cgi-bin/message/subscribe/send?access_token={accessToken}";
            var response = await _http.PostAsJsonAsync(url, payload);
            var body = await response.Content.ReadFromJsonAsync<WeChatApiResponse>();

            if (body?.Errcode != 0)
            {
                _logger.LogWarning("发送订阅消息失败 openId={OpenId} errcode={ErrCode} errmsg={ErrMsg}",
                    openId, body?.Errcode, body?.Errmsg);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "发送订阅消息异常 openId={OpenId}", openId);
            return false;
        }
    }

    /// <summary>
    /// 发送预约成功通知
    /// </summary>
    public async Task<bool> SendBookingSuccessAsync(string openId, string customerName, string serviceName, DateTime appointmentDate, string startTime)
    {
        var templateId = _config["WeChat:MiniApp:Templates:BookingSuccess"];
        if (string.IsNullOrEmpty(templateId)) return false;

        var data = new Dictionary<string, object>
        {
            ["thing1"] = new { value = customerName },
            ["thing2"] = new { value = serviceName },
            ["date3"] = new { value = $"{appointmentDate:yyyy-MM-dd} {startTime}" },
            ["thing4"] = new { value = "请按时到店，如有变动请提前取消" }
        };

        return await SendSubscribeMessageAsync(openId, templateId, data, "pages/order/list");
    }

    /// <summary>
    /// 发送预约提醒通知
    /// </summary>
    public async Task<bool> SendBookingRemindAsync(string openId, string customerName, string serviceName, DateTime appointmentDate, string startTime)
    {
        var templateId = _config["WeChat:MiniApp:Templates:BookingRemind"];
        if (string.IsNullOrEmpty(templateId)) return false;

        var data = new Dictionary<string, object>
        {
            ["thing1"] = new { value = customerName },
            ["thing2"] = new { value = serviceName },
            ["date3"] = new { value = $"{appointmentDate:yyyy-MM-dd} {startTime}" },
            ["thing4"] = new { value = "预约即将开始，请准时到店" }
        };

        return await SendSubscribeMessageAsync(openId, templateId, data, "pages/order/list");
    }

    /// <summary>
    /// 发送预约取消通知
    /// </summary>
    public async Task<bool> SendBookingCancelAsync(string openId, string customerName, string serviceName, string cancelReason)
    {
        var templateId = _config["WeChat:MiniApp:Templates:BookingCancel"];
        if (string.IsNullOrEmpty(templateId)) return false;

        var data = new Dictionary<string, object>
        {
            ["thing1"] = new { value = customerName },
            ["thing2"] = new { value = serviceName },
            ["thing3"] = new { value = string.IsNullOrWhiteSpace(cancelReason) ? "无" : cancelReason }
        };

        return await SendSubscribeMessageAsync(openId, templateId, data, "pages/order/list");
    }

    // ===== Response Models =====

    private class WeChatTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("errmsg")]
        public string? ErrMsg { get; set; }
    }

    private class JsCode2SessionResponse
    {
        [JsonPropertyName("openid")]
        public string? OpenId { get; set; }

        [JsonPropertyName("session_key")]
        public string? SessionKey { get; set; }

        [JsonPropertyName("unionid")]
        public string? UnionId { get; set; }

        [JsonPropertyName("errmsg")]
        public string? ErrMsg { get; set; }

        [JsonPropertyName("errcode")]
        public int ErrCode { get; set; }
    }

    private class WeChatApiResponse
    {
        [JsonPropertyName("errcode")]
        public int Errcode { get; set; }

        [JsonPropertyName("errmsg")]
        public string? Errmsg { get; set; }
    }
}