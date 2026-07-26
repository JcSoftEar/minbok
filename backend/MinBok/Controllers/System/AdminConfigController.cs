using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;
using MinBok.Services.Notification;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/admin/config")]
[Authorize]
[SystemAdminOnly]
public class AdminConfigController : ControllerBase
{
    private readonly ConfigService _configService;
    private readonly DingTalkWebhookSender _dingtalkSender;

    public AdminConfigController(ConfigService configService, DingTalkWebhookSender dingtalkSender)
    {
        _configService = configService;
        _dingtalkSender = dingtalkSender;
    }

    [HttpGet("{key}")]
    [Permission("system:config:query")]
    public async Task<ApiResponse> GetConfig(string key)
    {
        var value = await _configService.GetConfigValue(key);
        return ApiResponse.Success(new { key, value });
    }

    [HttpPut("{key}")]
    [Permission("system:config:edit")]
    public async Task<ApiResponse> UpdateConfig(string key, [FromBody] UpdateConfigRequest request)
    {
        await _configService.Update(new Dictionary<string, string>
        {
            { request.ConfigKey, request.ConfigValue }
        });
        return ApiResponse.Success(null, "保存成功");
    }

    [HttpGet("list")]
    [Permission("system:config:query")]
    public async Task<ApiResponse> GetList()
    {
        return await _configService.GetAll();
    }

    [HttpPost("test-dingtalk")]
    [Permission("system:config:edit")]
    public async Task<ApiResponse> TestDingTalk()
    {
        var message = new NotificationMessage
        {
            To = "",
            Title = "测试消息",
            Body = "### 这是一条测试消息\n\n如果您能看到这条消息，说明钉钉Webhook配置成功！\n\n发送时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            Channel = 4,
            TenantId = 0,
            ApprovalId = 0
        };

        var result = await _dingtalkSender.SendAsync(message);
        if (result.Success)
        {
            return ApiResponse.Success(null, "测试消息发送成功");
        }
        else
        {
            return ApiResponse.Error("测试消息发送失败：" + result.ErrorMessage);
        }
    }
}