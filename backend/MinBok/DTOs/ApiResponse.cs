using System.ComponentModel.DataAnnotations;
using MinBok.Common;

namespace MinBok.DTOs;

public class ApiResponse
{
    public int Code { get; set; } = 200;
    public string Message { get; set; } = "成功";
    public object? Data { get; set; }
    public int? Total { get; set; }

    public static ApiResponse Success(object? data = null, string message = "成功")
        => new() { Code = 200, Message = message, Data = data };

    public static ApiResponse SuccessWithTotal(object? data, int total, string message = "成功")
        => new() { Code = 200, Message = message, Data = data, Total = total };

    public static ApiResponse Error(string message = "失败", int code = 500)
        => new() { Code = code, Message = message };

    public static ApiResponse Unauthorized(string message = "未认证")
        => new() { Code = 401, Message = message };

    public static ApiResponse Forbidden(string message = "无权限")
        => new() { Code = 403, Message = message };
}

public class PagedRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class LoginRequest
{
    [Required(ErrorMessage = "用户名不能为空")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public UserInfo User { get; set; } = null!;
}

public class UserInfo
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public List<string> Roles { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
}

public class UpdateProfileRequest
{
    public string Nickname { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
}

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "旧密码不能为空")]
    public string OldPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "新密码不能为空")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度至少6位")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "确认密码不能为空")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class CreateUserRequest
{
    [Required(ErrorMessage = "用户名不能为空")]
    [StringLength(50, MinimumLength = 2)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "昵称不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Nickname { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }
    public List<long> RoleIds { get; set; } = new();
    public byte Status { get; set; } = 1;
}

public class UpdateUserRequest
{
    public long? Id { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public List<long> RoleIds { get; set; } = new();
    public byte Status { get; set; } = 1;
}

public class CreateRoleRequest
{
    [Required(ErrorMessage = "角色名称不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "角色编码不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }
}

public class UpdateRoleRequest
{
    public long? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class CreateFeatureRequest
{
    [Required(ErrorMessage = "功能编码不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "功能名称不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }

    [MaxLength(50)]
    public string? Icon { get; set; }

    public int Sort { get; set; } = 0;

    public byte Status { get; set; } = 1;
}

public class UpdateFeatureRequest
{
    public long? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public int Sort { get; set; } = 0;
}

public class CreatePermissionRequest
{
    public long ParentId { get; set; } = 0;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public byte Type { get; set; }
    public string? Path { get; set; }
    public string? Component { get; set; }
    public string? Icon { get; set; }
    public int Sort { get; set; } = 0;
    public byte Visible { get; set; } = 1;
}

public class UpdatePermissionRequest
{
    public long? Id { get; set; }
    public long ParentId { get; set; } = 0;
    public string Name { get; set; } = string.Empty;
    public byte Type { get; set; }
    public string? Path { get; set; }
    public string? Component { get; set; }
    public string? Icon { get; set; }
    public int Sort { get; set; } = 0;
    public byte Visible { get; set; } = 1;
}

public class PermissionTreeItem
{
    public long Id { get; set; }
    public long ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public byte Type { get; set; }
    public string? Path { get; set; }
    public string? Component { get; set; }
    public string? Icon { get; set; }
    public int Sort { get; set; }
    public byte Visible { get; set; }
    public DateTime CreateTime { get; set; }
    public List<PermissionTreeItem> Children { get; set; } = new();
}

public class RolePermissionsRequest
{
    public List<long> PermissionIds { get; set; } = new();
}

public class OperationLogQuery : PagedRequest
{
    public string? Operator { get; set; }
    public string? Module { get; set; }
    public string? OperationType { get; set; }
    public string? IpAddress { get; set; }
    public byte? Status { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}

public class ExceptionLogQuery : PagedRequest
{
    public string? Message { get; set; }
    public string? ExceptionType { get; set; }
    public string? Operator { get; set; }
    public string? IpAddress { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}

public class CleanLogRequest
{
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}

public class UserQuery : PagedRequest
{
    public string? Username { get; set; }
    public string? Nickname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public byte? Status { get; set; }
    public long? RoleId { get; set; }
}

public class RoleQuery : PagedRequest
{
    public string? Name { get; set; }
    public string? Code { get; set; }
}

public class TenantQuery : PagedRequest
{
    public string? Name { get; set; }
    public string? TenantCode { get; set; }
    public string? ContactName { get; set; }
}

public class CreateTenantRequest
{
    [Required(ErrorMessage = "租户名称不能为空")]
    [StringLength(100, MinimumLength = 1)]
    public string TenantName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? TenantCode { get; set; }

    [Required(ErrorMessage = "联系人不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string ContactName { get; set; } = string.Empty;

    [Required(ErrorMessage = "联系电话不能为空")]
    [StringLength(20, MinimumLength = 1)]
    public string ContactPhone { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Email { get; set; }
    public IndustryType IndustryType { get; set; } = IndustryType.BeautyHair;
    public long? PackageId { get; set; }
    public DateTime? PackageExpireTime { get; set; }

    [StringLength(50, MinimumLength = 2)]
    public string? AdminUsername { get; set; }

    [StringLength(100, MinimumLength = 6)]
    public string? AdminPassword { get; set; }
}

public class UpdateTenantRequest
{
    public long? Id { get; set; }
    public string? TenantName { get; set; }
    public string? TenantCode { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public byte Status { get; set; } = 1;
    public long? PackageId { get; set; }
    public DateTime? PackageExpireTime { get; set; }

    // 功能配置（从套餐复制，可独立调整）
    public int? StaffLimit { get; set; }
    public int? StoreLimit { get; set; }
    public int? MonthOrderLimit { get; set; }
    public int? SmsBalance { get; set; }
}

public class TenantUserQuery : PagedRequest
{
    public long? TenantId { get; set; }
    public string? Username { get; set; }
    public string? RealName { get; set; }
}

public class CreateTenantUserRequest
{
    public long TenantId { get; set; }

    [Required(ErrorMessage = "用户名不能为空")]
    [StringLength(50, MinimumLength = 2)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "姓名不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string RealName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }
    public long? RoleId { get; set; }
}

public class UpdateTenantUserTenantRequest
{
    public string? RealName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public long? RoleId { get; set; }
    public byte Status { get; set; } = 1;
}

public class ResetTenantUserPasswordRequest
{
    public string Password { get; set; } = string.Empty;
}

public class UpdateTenantUserRequest
{
    public long? Id { get; set; }
    public string? RealName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public byte Status { get; set; } = 1;
}

public class TenantLoginRequest
{
    [Required(ErrorMessage = "用户名不能为空")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    public string Password { get; set; } = string.Empty;
}

public class TenantLoginResponse
{
    public string Token { get; set; } = string.Empty;
    public TenantUserInfo User { get; set; } = null!;
}

public class TenantUserInfo
{
    public long Id { get; set; }
    public long TenantId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string RealName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public long? RoleId { get; set; }
    public List<string> Permissions { get; set; } = new();
    public long PackageId { get; set; }
    public string PackageName { get; set; } = string.Empty;
}

public class UpdateTenantProfileRequest
{
    public string RealName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class RegisterRequest
{
    [Required(ErrorMessage = "用户名不能为空")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "用户名长度2-50个字符")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "姓名不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string RealName { get; set; } = string.Empty;

    [Required(ErrorMessage = "手机号不能为空")]
    [StringLength(20, MinimumLength = 11)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度至少6位")]
    public string Password { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Plan { get; set; } // "free", "basic", "standard", "business", "enterprise"

    public IndustryType IndustryType { get; set; } = IndustryType.Other;

    [StringLength(100, MinimumLength = 1, ErrorMessage = "门店名称长度1-100个字符")]
    public string? StoreName { get; set; }

    [StringLength(200)]
    public string? StoreAddress { get; set; }

    [StringLength(20)]
    public string? StorePhone { get; set; }

    [StringLength(50)]
    public string? BusinessHours { get; set; }
}

public class RegisterResponse
{
    public string Token { get; set; } = string.Empty;
    public long ExpiresIn { get; set; }
    public RegisterUserInfo User { get; set; } = null!;
    public RegisterTenantInfo Tenant { get; set; } = null!;
}

public class RegisterUserInfo
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string RealName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class RegisterTenantInfo
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class StoreQuery : PagedRequest
{
    public long? TenantId { get; set; }
    public string? StoreName { get; set; }
}

public class CreateStoreRequest
{
    public long TenantId { get; set; }

    [Required(ErrorMessage = "门店名称不能为空")]
    [StringLength(100, MinimumLength = 1)]
    public string StoreName { get; set; } = string.Empty;

    [Required(ErrorMessage = "联系人不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string ContactName { get; set; } = string.Empty;

    [Required(ErrorMessage = "联系电话不能为空")]
    [StringLength(20, MinimumLength = 1)]
    public string ContactPhone { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Address { get; set; }

    [MaxLength(50)]
    public string? BusinessHours { get; set; }
}

public class UpdateStoreRequest
{
    public long? Id { get; set; }
    public string? StoreName { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? Address { get; set; }
    public string? BusinessHours { get; set; }
    public byte Status { get; set; } = 1;
}

// Service Category
public class ServiceCategoryQuery : PagedRequest
{
    public string? Name { get; set; }
}

public class CreateServiceCategoryRequest
{
    [Required(ErrorMessage = "分类名称不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
    public int Sort { get; set; } = 0;
}

public class UpdateServiceCategoryRequest
{
    public long? Id { get; set; }
    public string? Name { get; set; }
    public int Sort { get; set; }
    public byte Status { get; set; } = 1;
}

// Service Item
public class ServiceItemQuery : PagedRequest
{
    public long? CategoryId { get; set; }
    public string? Name { get; set; }
}

public class CreateServiceItemRequest
{
    public long CategoryId { get; set; }

    [Required(ErrorMessage = "服务项目名称不能为空")]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "服务时长范围1-1440分钟")]
    public int Duration { get; set; } = 30;

    [Range(0, 999999)]
    public decimal Price { get; set; }

    [Range(0, 999999)]
    public decimal? OriginalPrice { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

public class UpdateServiceItemRequest
{
    public long? Id { get; set; }
    public long CategoryId { get; set; }
    public string? Name { get; set; }
    public int Duration { get; set; } = 30;
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public byte Status { get; set; } = 1;
}

// Staff
public class StaffQuery : PagedRequest
{
    public long? StoreId { get; set; }
    public string? Name { get; set; }
}

public class CreateStaffRequest
{
    public long StoreId { get; set; }

    [Required(ErrorMessage = "员工姓名不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(500)]
    public string? Avatar { get; set; }

    [MaxLength(50)]
    public string? Title { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}

public class UpdateStaffRequest
{
    public long? Id { get; set; }
    public long StoreId { get; set; }
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public byte Status { get; set; } = 1;
}

// Store Service Item binding
public class StoreServiceItemQuery : PagedRequest
{
    public long? StoreId { get; set; }
    public long? ServiceItemId { get; set; }
}

public class CreateStoreServiceItemRequest
{
    public long StoreId { get; set; }
    public long ServiceItemId { get; set; }
    public decimal? Price { get; set; }
    public int? Duration { get; set; }
}

public class UpdateStoreServiceItemRequest
{
    public long? Id { get; set; }
    public decimal? Price { get; set; }
    public int? Duration { get; set; }
    public byte Status { get; set; } = 1;
}

public class TenantRoleQuery : PagedRequest
{
    public string? Name { get; set; }
}

public class CreateTenantRoleRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateTenantRoleRequest
{
    public long? Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public byte Status { get; set; } = 1;
}

public class TenantRolePermissionRequest
{
    public List<string> PermissionCodes { get; set; } = new();
}

// Staff Schedule
public class ScheduleQuery : PagedRequest
{
    public long? StoreId { get; set; }
    public long? StaffId { get; set; }
}

public class CreateScheduleRequest
{
    public long StoreId { get; set; }
    public long StaffId { get; set; }
    /// <summary>排班类型 0=每周重复 1=指定日期</summary>
    public byte DateType { get; set; }
    /// <summary>周几：0=周日 1=周一 … 6=周六</summary>
    public int? DayOfWeek { get; set; }
    /// <summary>指定日期</summary>
    public DateTime? SpecificDate { get; set; }
    public string StartTime { get; set; } = "09:00";
    public string EndTime { get; set; } = "18:00";
}

public class UpdateScheduleRequest
{
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public byte Status { get; set; } = 1;
}

// Customer
public class CustomerQuery : PagedRequest
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
}

public class CreateCustomerRequest
{
    [Required(ErrorMessage = "客户姓名不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "联系电话不能为空")]
    [StringLength(20, MinimumLength = 1)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Remark { get; set; }
}

public class UpdateCustomerRequest
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Remark { get; set; }
}

// Reservation
public class ReservationQuery : PagedRequest
{
    public long? StoreId { get; set; }
    public long? CustomerId { get; set; }
    public string? CustomerPhone { get; set; }
    public byte? Status { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}

public class CreateReservationRequest
{
    public long StoreId { get; set; }
    public long? CustomerId { get; set; }

    [Required(ErrorMessage = "客户姓名不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "联系电话不能为空")]
    [StringLength(20, MinimumLength = 1)]
    public string CustomerPhone { get; set; } = string.Empty;

    public DateTime AppointmentDate { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }
    public List<CreateReservationItemRequest> Items { get; set; } = new();
}

public class CreateReservationItemRequest
{
    public long ServiceItemId { get; set; }
    public long? StaffId { get; set; }
    public string StartTime { get; set; } = string.Empty;
}

public class ConfirmReservationRequest
{
    public List<ConfirmItemRequest> Items { get; set; } = new();
}

public class ConfirmItemRequest
{
    /// <summary>预约项目ID</summary>
    public long ItemId { get; set; }
    /// <summary>员工ID，null 表示随机安排</summary>
    public long? StaffId { get; set; }
    /// <summary>开始时间，如 09:00</summary>
    public string StartTime { get; set; } = string.Empty;
}

public class CancelReservationRequest
{
    [Required(ErrorMessage = "取消原因不能为空")]
    [MaxLength(200)]
    public string Reason { get; set; } = string.Empty;

    /// <summary>customer=客户取消 merchant=商家取消</summary>
    [MaxLength(20)]
    public string CancelBy { get; set; } = "merchant";
}

/// <summary>延期预约请求</summary>
public class PostponeReservationRequest
{
    /// <summary>新的预约日期</summary>
    [Required]
    public DateTime AppointmentDate { get; set; }

    /// <summary>项目时间（每个项目新的开始时间）</summary>
    public List<PostponeItemRequest> Items { get; set; } = new();
}

public class PostponeItemRequest
{
    /// <summary>预约项目ID</summary>
    public long ItemId { get; set; }
    /// <summary>新的开始时间，如 09:00</summary>
    public string StartTime { get; set; } = string.Empty;
}

// ===== Client (C-side mini-program) DTOs =====

public class SendSmsCodeRequest
{
    [Required(ErrorMessage = "手机号不能为空")]
    [StringLength(20, MinimumLength = 11)]
    public string Phone { get; set; } = string.Empty;
}

public class ClientRescheduleRequest
{
    /// <summary>新的预约日期</summary>
    public DateTime AppointmentDate { get; set; }

    /// <summary>新的开始时间 HH:mm，为空则只改日期不改时间</summary>
    public string? StartTime { get; set; }
}

public class SendCodeRequest
{
    [Required(ErrorMessage = "手机号不能为空")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "手机号格式不正确")]
    public string Phone { get; set; } = string.Empty;
}

public class ClientLoginRequest
{
    [Required(ErrorMessage = "手机号不能为空")]
    [StringLength(20, MinimumLength = 11)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "验证码不能为空")]
    [StringLength(10, MinimumLength = 1)]
    public string Code { get; set; } = string.Empty;
}

public class ClientLoginResponse
{
    public string Token { get; set; } = string.Empty;
    public CustomerInfo Customer { get; set; } = null!;
}

public class WechatLoginRequest
{
    [Required(ErrorMessage = "微信登录凭证不能为空")]
    public string Code { get; set; } = string.Empty;
}

public class CustomerInfo
{
    public long Id { get; set; }
    public long TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public byte? Gender { get; set; }
    public DateTime? LastLoginTime { get; set; }
}

public class UpdateClientProfileRequest
{
    [MaxLength(50)]
    public string? Name { get; set; }

    [MaxLength(500)]
    public string? Avatar { get; set; }

    public byte? Gender { get; set; }
}

public class ClientTenantInfo
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Logo { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactWechat { get; set; }
    public string? Theme { get; set; }
}

public class PasswordLoginRequest
{
    [Required(ErrorMessage = "手机号不能为空")]
    [StringLength(20, MinimumLength = 11)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public class SetPasswordRequest
{
    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    [Required(ErrorMessage = "手机号不能为空")]
    [StringLength(20, MinimumLength = 11)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "验证码不能为空")]
    [StringLength(10, MinimumLength = 1)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public class CreateTenantPermissionRequest
{
    public long ParentId { get; set; } = 0;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public byte Type { get; set; }
    public string Module { get; set; } = string.Empty;
    public string? Action { get; set; }
    public string? Path { get; set; }
    public string? Icon { get; set; }
    public int Sort { get; set; } = 0;
    public byte Visible { get; set; } = 1;
    public byte Status { get; set; } = 1;
}

public class UpdateTenantPermissionRequest
{
    public long? Id { get; set; }
    public long ParentId { get; set; } = 0;
    public string Name { get; set; } = string.Empty;
    public byte Type { get; set; }
    public string Module { get; set; } = string.Empty;
    public string? Action { get; set; }
    public string? Path { get; set; }
    public string? Icon { get; set; }
    public int Sort { get; set; } = 0;
    public byte Visible { get; set; } = 1;
    public byte Status { get; set; } = 1;
}

public class TenantPermissionTreeItem
{
    public long Id { get; set; }
    public long ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public byte Type { get; set; }
    public string Module { get; set; } = string.Empty;
    public string? FeatureCode { get; set; }
    public string? Action { get; set; }
    public string? Path { get; set; }
    public string? Icon { get; set; }
    public int Sort { get; set; }
    public byte Visible { get; set; }
    public byte Status { get; set; }
    public bool IsChecked { get; set; }
    public List<TenantPermissionTreeItem> Children { get; set; } = new();
}

public class UpdatePackagePermissionsRequest
{
    public List<string> PermissionCodes { get; set; } = new();
}

// ===== Member =====

public class MemberQuery : PagedRequest
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public int? Level { get; set; }
}

public class CreateMemberRequest
{
    public long? CustomerId { get; set; }

    [Required(ErrorMessage = "会员姓名不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "联系电话不能为空")]
    [StringLength(20, MinimumLength = 1)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Avatar { get; set; }
    public byte? Gender { get; set; }
    public int Level { get; set; } = 1;
    public long Points { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }
}

public class UpdateMemberRequest
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public byte? Gender { get; set; }
    public string? Remark { get; set; }
    public byte? Status { get; set; }
}

public class ConvertMemberRequest
{
    public long CustomerId { get; set; }
    public int Level { get; set; } = 1;
    public string? Remark { get; set; }
}

public class AdjustPointsRequest
{
    public long Delta { get; set; }
    public string? Remark { get; set; }
}

public class AdjustLevelRequest
{
    public int Level { get; set; }
    public string? Remark { get; set; }
}

// ===== Card =====

public class CardQuery : PagedRequest
{
    public long? MemberId { get; set; }
    public string? CardNo { get; set; }
    public byte? CardType { get; set; }
    public byte? Status { get; set; }
}

public class CreateCardRequest
{
    public long MemberId { get; set; }

    [Required(ErrorMessage = "卡号不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string CardNo { get; set; } = string.Empty;

    [Range(0, 255)]
    public byte CardType { get; set; }

    [Range(0, 9999999)]
    public decimal Balance { get; set; }

    [Range(0, 99999)]
    public int RemainCount { get; set; }

    [Range(0, 1)]
    public decimal Discount { get; set; } = 1.00m;
    public DateTime? ExpireTime { get; set; }
    public long GiftPoints { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }
}

public class UpdateCardRequest
{
    public decimal? Discount { get; set; }
    public DateTime? ExpireTime { get; set; }
    public string? Remark { get; set; }
    public byte? Status { get; set; }
}

public class RechargeCardRequest
{
    public decimal Amount { get; set; }
    public long GiftPoints { get; set; }
    public string? Remark { get; set; }
}

public class ConsumeCardRequest
{
    public decimal Amount { get; set; }
    public long? ReservationId { get; set; }
    public string? Remark { get; set; }
}

public class RefundCardRequest
{
    public decimal Amount { get; set; }
    public long? ReservationId { get; set; }
    public string? Remark { get; set; }
}

// ===== Member Transaction =====

public class MemberTransactionQuery : PagedRequest
{
    public long? MemberId { get; set; }
    public long? CardId { get; set; }
    public long? ReservationId { get; set; }
    public byte? Type { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}

// ===== Member Level =====

public class MemberLevelQuery : PagedRequest
{
    public string? Name { get; set; }
    public byte? Status { get; set; }
}

public class CreateMemberLevelRequest
{
    [Required(ErrorMessage = "等级名称不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
    public int Sort { get; set; }
    public long MinPoints { get; set; }

    [Range(0, 1)]
    public decimal Discount { get; set; } = 1.00m;
    public long GiftPoints { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }
}

public class UpdateMemberLevelRequest
{
    public string? Name { get; set; }
    public int? Sort { get; set; }
    public long? MinPoints { get; set; }
    public decimal? Discount { get; set; }
    public long? GiftPoints { get; set; }
    public string? Remark { get; set; }
    public byte? Status { get; set; }
}

// ===== Schedule Shift =====

public class ScheduleShiftQuery : PagedRequest
{
    public string? ShiftType { get; set; }
}

public class CreateScheduleShiftRequest
{
    [Required(ErrorMessage = "班次名称不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string ShiftType { get; set; } = "custom";

    [Required(ErrorMessage = "开始时间不能为空")]
    [MaxLength(10)]
    public string StartTime { get; set; } = "09:00";

    [Required(ErrorMessage = "结束时间不能为空")]
    [MaxLength(10)]
    public string EndTime { get; set; } = "18:00";

    [MaxLength(20)]
    public string? Color { get; set; }
    public int Sort { get; set; } = 0;
}

public class UpdateScheduleShiftRequest
{
    [StringLength(50, MinimumLength = 1)]
    public string? Name { get; set; }

    [MaxLength(20)]
    public string? ShiftType { get; set; }

    [MaxLength(10)]
    public string? StartTime { get; set; }

    [MaxLength(10)]
    public string? EndTime { get; set; }

    [MaxLength(20)]
    public string? Color { get; set; }
    public int? Sort { get; set; }
    public byte? Status { get; set; }
}

// ===== Staff Shift =====

public class StaffShiftQuery : PagedRequest
{
    public long? StaffId { get; set; }
    public long? ShiftId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}

public class CreateStaffShiftRequest
{
    public long StaffId { get; set; }
    public long ShiftId { get; set; }
    public DateTime WorkDate { get; set; }

    [MaxLength(200)]
    public string? Remark { get; set; }
}

public class UpdateStaffShiftRequest
{
    public long? ShiftId { get; set; }
    public byte? Status { get; set; }

    [MaxLength(200)]
    public string? Remark { get; set; }
}

public class BatchCreateStaffShiftRequest
{
    [Required(ErrorMessage = "员工列表不能为空")]
    [MinLength(1, ErrorMessage = "至少选择一名员工")]
    public List<long> StaffIds { get; set; } = new();
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    /// <summary>排班模式: fixed=固定班次 rotation=轮班制 custom=自定义</summary>
    [MaxLength(20)]
    public string Mode { get; set; } = "fixed";
    /// <summary>固定班次时使用的ShiftId</summary>
    public long? FixedShiftId { get; set; }
    /// <summary>轮班制班次ID列表</summary>
    public List<long> RotationShiftIds { get; set; } = new();
    /// <summary>休息日 (0=周日 1=周一 ... 6=周六)</summary>
    public List<int> RestDays { get; set; } = new();
}

// ===== Swap Request =====

public class SwapRequestQuery : PagedRequest
{
    public byte? Status { get; set; }
}

public class CreateSwapRequestRequest
{
    public long ApplicantId { get; set; }
    public long ApplicantShiftId { get; set; }
    public DateTime ApplicantDate { get; set; }
    public long? TargetId { get; set; }
    public long? TargetShiftId { get; set; }
    public DateTime? TargetDate { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }
}

public class ApproveSwapRequest
{
    [Range(0, 2)]
    public byte Status { get; set; } = 1;

    [MaxLength(500)]
    public string? Remark { get; set; }
}

// ===== Report =====

public class ReportQuery
{
    public string? TimeRange { get; set; } = "30days";
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public long? StaffId { get; set; }
    public long? ServiceId { get; set; }
}

// ===== Coupon =====

public class CouponQuery : PagedRequest
{
    [MaxLength(20)]
    public string? CouponType { get; set; }
    public byte? Status { get; set; }
}

public class CreateCouponRequest
{
    [Required(ErrorMessage = "优惠券名称不能为空")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "优惠券名称长度1-100个字符")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "优惠券类型不能为空")]
    [MaxLength(20)]
    public string CouponType { get; set; } = "manjian";

    [Range(0, 999999, ErrorMessage = "面额范围0-999999")]
    public decimal Amount { get; set; }

    [Range(0, 999999)]
    public decimal? Threshold { get; set; }

    [Range(0, 1)]
    public byte ExpiryType { get; set; } = 0;

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    [Range(1, 365)]
    public int? ValidDays { get; set; }

    [Range(1, 99999, ErrorMessage = "发放数量范围1-99999")]
    public int TotalCount { get; set; } = 100;

    [Range(1, 99999, ErrorMessage = "每人限领范围1-99999")]
    public int LimitPerUser { get; set; } = 1;

    [MaxLength(20)]
    public string? Scope { get; set; } = "all";

    [MaxLength(500)]
    public string? Description { get; set; }
}

public class UpdateCouponRequest
{
    [StringLength(100, MinimumLength = 1)]
    public string? Name { get; set; }

    [Range(0, 999999)]
    public decimal? Amount { get; set; }

    [Range(0, 999999)]
    public decimal? Threshold { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    [Range(1, 365)]
    public int? ValidDays { get; set; }

    [Range(1, 99999)]
    public int? TotalCount { get; set; }

    [Range(1, 99999)]
    public int? LimitPerUser { get; set; }

    [MaxLength(20)]
    public string? Scope { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
    public byte? Status { get; set; }
}

// ===== Marketing Activity =====

public class ActivityQuery : PagedRequest
{
    [MaxLength(20)]
    public string? Status { get; set; }
}

public class CreateActivityRequest
{
    [Required(ErrorMessage = "活动名称不能为空")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "活动名称长度1-100个字符")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "活动类型不能为空")]
    [MaxLength(30)]
    public string ActivityType { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(2000)]
    public string? Rules { get; set; }
}

public class UpdateActivityRequest
{
    [StringLength(100, MinimumLength = 1)]
    public string? Name { get; set; }

    [MaxLength(30)]
    public string? ActivityType { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(2000)]
    public string? Rules { get; set; }
    public byte? Status { get; set; }
}

public class LinkServiceItemsRequest
{
    [Required(ErrorMessage = "服务项目ID列表不能为空")]
    [MinLength(1, ErrorMessage = "至少选择一个服务项目")]
    public List<long> ServiceItemIds { get; set; } = new();
}

// ===== Auth Booking (logged-in customer) =====

public class ClientCreateReservationRequest
{
    public long StoreId { get; set; }
    [MaxLength(50)]
    public string? CustomerName { get; set; }
    [MaxLength(20)]
    public string? CustomerPhone { get; set; }
    [MaxLength(10)]
    public string? Code { get; set; }
    public DateTime AppointmentDate { get; set; }
    [MaxLength(500)]
    public string? Remark { get; set; }
    public List<ClientCreateReservationItemRequest> Items { get; set; } = new();
}

public class ClientCreateReservationItemRequest
{
    public long ServiceItemId { get; set; }
    public long? StaffId { get; set; }
    public string StartTime { get; set; } = string.Empty;
}
