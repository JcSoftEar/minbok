using System.ComponentModel.DataAnnotations;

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
    public string Username { get; set; } = string.Empty;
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
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string? Email { get; set; }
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
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateRoleRequest
{
    public long? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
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
    public string TenantName { get; set; } = string.Empty;
    public string? TenantCode { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public byte IndustryType { get; set; } = 1;
    public long? PackageId { get; set; }
    public DateTime? PackageExpireTime { get; set; }
    public string? AdminUsername { get; set; }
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
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string RealName { get; set; } = string.Empty;
    public string? Phone { get; set; }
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
    public string Username { get; set; } = string.Empty;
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
}

public class UpdateTenantProfileRequest
{
    public string RealName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string RealName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Plan { get; set; } // "free", "basic", "standard", "business", "enterprise"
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
    public string StoreName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string? Address { get; set; }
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
    public string Name { get; set; } = string.Empty;
    public int Duration { get; set; } = 30;
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string? Description { get; set; }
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
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public string? Title { get; set; }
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
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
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
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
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
    public long ItemId { get; set; }
    public long? StaffId { get; set; }
    public string StartTime { get; set; } = string.Empty;
}

public class CancelReservationRequest
{
    [MaxLength(200)]
    public string Reason { get; set; } = string.Empty;
    /// <summary>customer=客户取消 merchant=商家取消</summary>
    public string CancelBy { get; set; } = "merchant";
}

// ===== Client (C-side mini-program) DTOs =====

public class SendSmsCodeRequest
{
    public string Phone { get; set; } = string.Empty;
}

public class ClientLoginRequest
{
    public string Phone { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class ClientLoginResponse
{
    public string Token { get; set; } = string.Empty;
    public CustomerInfo Customer { get; set; } = null!;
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
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public byte? Gender { get; set; }
    public int Level { get; set; } = 1;
    public long Points { get; set; }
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
    public string CardNo { get; set; } = string.Empty;
    public byte CardType { get; set; }
    public decimal Balance { get; set; }
    public int RemainCount { get; set; }
    public decimal Discount { get; set; } = 1.00m;
    public DateTime? ExpireTime { get; set; }
    public long GiftPoints { get; set; }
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
    public string Name { get; set; } = string.Empty;
    public int Sort { get; set; }
    public long MinPoints { get; set; }
    public decimal Discount { get; set; } = 1.00m;
    public long GiftPoints { get; set; }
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
