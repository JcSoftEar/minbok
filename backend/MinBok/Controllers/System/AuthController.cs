using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.DTOs;
using MinBok.Services.System;
using MinBok.Services.Tenant;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly TenantAuthService _tenantAuthService;
    private readonly UserService _userService;

    public AuthController(AuthService authService, TenantAuthService tenantAuthService, UserService userService)
    {
        _authService = authService;
        _tenantAuthService = tenantAuthService;
        _userService = userService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ApiResponse> Login([FromBody] LoginRequest request)
    {
        return await _authService.Login(request);
    }

    [HttpPost("tenant-login")]
    [AllowAnonymous]
    public async Task<ApiResponse> TenantLogin([FromBody] TenantLoginRequest request)
    {
        return await _tenantAuthService.Login(request);
    }

    [HttpPost("logout")]
    public ApiResponse Logout()
    {
        return ApiResponse.Success(null, "退出成功");
    }

    [HttpGet("menus")]
    public async Task<ApiResponse> GetMenus()
    {
        if (IsTenantUser())
        {
            var tenantId = GetTenantId();
            var tenantUserId = GetUserId();
            var menus = await _tenantAuthService.GetTenantMenus(tenantId, tenantUserId);
            return ApiResponse.Success(menus);
        }

        var userId = GetUserId();
        var adminMenus = await _authService.GetCurrentUserMenus(userId);
        return ApiResponse.Success(adminMenus);
    }

    [HttpGet("profile")]
    public async Task<ApiResponse> GetProfile()
    {
        if (IsTenantUser())
        {
            var tenantUserId = GetUserId();
            var user = await _tenantAuthService.GetProfile(tenantUserId);
            if (user == null)
                return ApiResponse.Error("用户不存在", 404);
            return ApiResponse.Success(user);
        }

        var userId = GetUserId();
        var adminUser = await _authService.GetCurrentUser(userId);
        if (adminUser == null)
            return ApiResponse.Error("用户不存在", 404);
        return ApiResponse.Success(adminUser);
    }

    [HttpPut("profile")]
    public async Task<ApiResponse> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        if (IsTenantUser())
        {
            var tenantUserId = GetUserId();
            var tenantRequest = new UpdateTenantProfileRequest
            {
                RealName = request.Nickname,
                Phone = request.Phone,
                Email = request.Email
            };
            return await _tenantAuthService.UpdateProfile(tenantUserId, tenantRequest);
        }

        var userId = GetUserId();
        return await _userService.UpdateProfile(userId, request);
    }

    [HttpPut("password")]
    public async Task<ApiResponse> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (IsTenantUser())
        {
            var tenantUserId = GetUserId();
            return await _tenantAuthService.ChangePassword(tenantUserId, request);
        }

        var userId = GetUserId();
        return await _userService.ChangePassword(userId, request);
    }

    private bool IsTenantUser()
    {
        return User.FindFirst("user_type")?.Value == "tenant";
    }

    private long GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return long.Parse(claim?.Value ?? "0");
    }

    private long GetTenantId()
    {
        var claim = User.FindFirst("tenant_id");
        return long.Parse(claim?.Value ?? "0");
    }
}
