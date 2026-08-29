using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.Client;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/auth")]
public class ClientAuthController : ControllerBase
{
    private readonly ClientAuthService _authService;

    public ClientAuthController(ClientAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("send-sms")]
    [AllowAnonymous]
    public async Task<ApiResponse> SendSms([FromBody] SendSmsCodeRequest request)
    {
        return await _authService.SendSmsCode(request);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ApiResponse> Login([FromBody] ClientLoginRequest request)
    {
        return await _authService.Login(request);
    }

    [HttpPost("wechat-login")]
    [AllowAnonymous]
    public async Task<ApiResponse> WechatLogin([FromBody] WechatLoginRequest request)
    {
        return await _authService.WechatLogin(request.Code);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ApiResponse> GetProfile()
    {
        var clientId = GetClientId();
        return await _authService.GetProfile(clientId);
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<ApiResponse> UpdateProfile([FromBody] UpdateClientProfileRequest request)
    {
        var clientId = GetClientId();
        return await _authService.UpdateProfile(clientId, request);
    }

    [HttpPost("password-login")]
    [AllowAnonymous]
    public async Task<ApiResponse> PasswordLogin([FromBody] PasswordLoginRequest request)
    {
        return await _authService.PasswordLogin(request);
    }

    [HttpPost("set-password")]
    [Authorize]
    public async Task<ApiResponse> SetPassword([FromBody] SetPasswordRequest request)
    {
        var clientId = GetClientId();
        return await _authService.SetPassword(clientId, request);
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<ApiResponse> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        return await _authService.ResetPassword(request);
    }

    private long GetClientId()
    {
        var claim = User.FindFirst("client_id");
        if (claim == null || !long.TryParse(claim.Value, out var id))
            throw new InvalidOperationException("Client ID not found in token");
        return id;
    }
}
