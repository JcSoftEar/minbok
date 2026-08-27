using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Services.Client;
using MinBok.Services.System;
using MinBok.Models;

namespace MinBok.Controllers.Client;

/// <summary>
/// 公开预约接口（无需登录），客户扫码后直接预约
/// </summary>
[ApiController]
[Route("api/v1/public/booking")]
[AllowAnonymous]
public class PublicBookingController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ClientAuthService _authService;
    private readonly RedisService _redis;
    private readonly ILogger<PublicBookingController> _logger;

    public PublicBookingController(AppDbContext db, ClientAuthService authService, RedisService redis, ILogger<PublicBookingController> logger)
    {
        _db = db;
        _authService = authService;
        _redis = redis;
        _logger = logger;
    }

    /// <summary>
    /// 获取预约所需的基础信息（商家信息、门店、服务项目）
    /// </summary>
    [HttpGet("{tenantId}/info")]
    public async Task<ApiResponse> GetBookingInfo(long tenantId)
    {
        var tenant = await _db.Tenants.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tenantId && t.Status == 1);
        if (tenant == null)
            return ApiResponse.Error("商家不存在或未启用", 404);

        if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < ChinaTime.Now)
            return ApiResponse.Error("商家套餐已到期", 410);

        var stores = await _db.Stores
            .AsNoTracking()
            .Where(s => s.TenantId == tenantId && s.Status == 1)
            .OrderBy(s => s.Id)
            .Select(s => new
            {
                s.Id,
                s.StoreName,
                s.Address,
                s.BusinessHours
            })
            .ToListAsync();

        var serviceItems = await _db.ServiceItems
            .AsNoTracking()
            .Where(s => s.TenantId == tenantId && s.Status == 1)
            .OrderByDescending(s => s.CreateTime)
            .Select(s => new
            {
                s.Id,
                s.CategoryId,
                CategoryName = _db.ServiceCategories
                    .Where(c => c.Id == s.CategoryId)
                    .Select(c => c.Name)
                    .FirstOrDefault(),
                s.Name,
                s.Duration,
                s.Price,
                s.OriginalPrice,
                s.Description,
                s.ImageUrl
            })
            .ToListAsync();

        // 返回所有门店的员工列表（前端按 storeId 过滤）
        var staffList = await _db.Staff
            .AsNoTracking()
            .Where(st => st.TenantId == tenantId && st.Status == 1)
            .OrderBy(st => st.StoreId)
            .ThenBy(st => st.Id)
            .Select(st => new
            {
                st.Id,
                st.StoreId,
                st.Name,
                st.Avatar,
                st.Title,
                st.Description
            })
            .ToListAsync();

        // 返回预约规则（按 storeId 分组）
        var storeIds = stores.Select(s => s.Id).ToList();
        var rawRules = await _db.BookingRules
            .AsNoTracking()
            .Where(r => r.TenantId == tenantId && storeIds.Contains(r.StoreId))
            .ToListAsync();

        var bookingRules = rawRules.Select(r => new
        {
            r.StoreId,
            r.Weekday,
            r.IsAvailable,
            TimeSlots = ParseTimeSlots(r.TimeSlots)
        }).ToList();

        return ApiResponse.Success(new
        {
            Tenant = new
            {
                tenant.Id,
                tenant.TenantName,
                tenant.ContactPhone,
                tenant.Theme
            },
            Stores = stores,
            ServiceItems = serviceItems,
            StaffList = staffList,
            BookingRules = bookingRules
        });
    }

    /// <summary>
    /// 发送预约验证码
    /// </summary>
    [HttpPost("{tenantId}/send-code")]
    public async Task<ApiResponse> SendCode(long tenantId, [FromBody] SendCodeRequest request)
    {
        try
        {
            // 60秒防刷（原子操作，避免 TOCTOU）
            var sendKey = $"booking:send:{tenantId}:{request.Phone}";
            var locked = await _redis.SetNxAsync(sendKey, "1", TimeSpan.FromSeconds(60));
            if (!locked)
                return ApiResponse.Error("请60秒后再试", 400);

            // 生成6位验证码，当前 Mock 固定为 "688888"
            var code = "688888";
            var codeKey = $"booking:code:{tenantId}:{request.Phone}";

            await _redis.SetAsync(codeKey, code, TimeSpan.FromMinutes(5));

            _logger.LogInformation("[SMS Mock] 发送验证码到 {Phone}：{Code}", request.Phone, code);

            return ApiResponse.Success(null, "验证码已发送");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Redis 发送验证码失败，Phone: {Phone}", request.Phone);
            return ApiResponse.Error("系统繁忙，请稍后重试", 500);
        }
    }

    /// <summary>
    /// 客户无需登录直接提交预约
    /// </summary>
    [HttpPost("{tenantId}/reservation")]
    public async Task<ApiResponse> CreateReservation(long tenantId, [FromBody] PublicCreateReservationRequest request)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId && t.Status == 1);
        if (tenant == null)
            return ApiResponse.Error("商家不存在或未启用", 404);

        if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < ChinaTime.Now)
            return ApiResponse.Error($"商家套餐已于 {tenant.PackageExpireTime.Value:yyyy-MM-dd} 到期", 410);

        if (string.IsNullOrWhiteSpace(request.Code))
            return ApiResponse.Error("请填写验证码", 400);

        try
        {
            var codeKey = $"booking:code:{tenantId}:{request.CustomerPhone}";
            var stored = await _redis.GetAsync(codeKey);
            if (string.IsNullOrEmpty(stored) || stored != request.Code)
                return ApiResponse.Error("验证码错误或已过期", 400);
            await _redis.DeleteAsync(codeKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Redis 验证码校验失败，TenantId: {TenantId}, Phone: {Phone}", tenantId, request.CustomerPhone);
            return ApiResponse.Error("系统繁忙，请稍后重试", 500);
        }

        if (request.Items.Count == 0)
            return ApiResponse.Error("请至少选择一个服务项目", 400);

        if (string.IsNullOrWhiteSpace(request.CustomerName))
            return ApiResponse.Error("请填写客户姓名", 400);

        if (string.IsNullOrWhiteSpace(request.CustomerPhone))
            return ApiResponse.Error("请填写手机号", 400);

        // 月预约数限制检查
        if (tenant.MonthOrderLimit > 0)
        {
            var now = ChinaTime.Now;
            var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = monthStart.AddMonths(1);
            var monthOrderCount = await _db.Reservations
                .CountAsync(r => r.TenantId == tenantId
                    && r.CreateTime >= monthStart
                    && r.CreateTime < monthEnd);
            if (monthOrderCount >= tenant.MonthOrderLimit)
                return ApiResponse.Error($"本月预约数已达上限（{tenant.MonthOrderLimit}个）", 400);
        }

        // 验证门店
        var store = await _db.Stores.FirstOrDefaultAsync(s => s.Id == request.StoreId && s.TenantId == tenantId && s.Status == 1);
        if (store == null)
            return ApiResponse.Error("门店不存在", 400);

        // 验证服务项目并计算价格/时长
        decimal totalPrice = 0;
        int totalDuration = 0;
        var validatedItems = new List<(PublicCreateReservationItemRequest req, ServiceItem serviceItem, string endTime)>();

        foreach (var item in request.Items)
        {
            if (item.ServiceItemId <= 0)
                return ApiResponse.Error("请选择有效的服务项目", 400);

            var serviceItem = await _db.ServiceItems
                .FirstOrDefaultAsync(si => si.Id == item.ServiceItemId && si.TenantId == tenantId);
            if (serviceItem == null || serviceItem.Status == 0)
                return ApiResponse.Error("服务项目不存在或已下架", 400);

            if (!TimeOnly.TryParse(item.StartTime, out var start))
                return ApiResponse.Error($"时间格式错误: {item.StartTime}", 400);

            var end = start.AddMinutes(serviceItem.Duration);
            var endStr = end.ToString("HH:mm");

            totalPrice += serviceItem.Price;
            totalDuration += serviceItem.Duration;
            validatedItems.Add((item, serviceItem, endStr));
        }

        // 查找或创建客户记录（按手机号匹配，同一租户下手机号唯一）
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Phone == request.CustomerPhone);
        if (customer == null)
        {
            if (!request.AgreeToTerms)
                return ApiResponse.Error("请先阅读并同意注册协议", 400);

            customer = new Customer
            {
                TenantId = tenantId,
                Name = request.CustomerName,
                Phone = request.CustomerPhone,
                CreateTime = ChinaTime.Now
            };
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
        }
        else if (customer.Name != request.CustomerName)
        {
            // 更新客户姓名（如果客户填了新名字）
            customer.Name = request.CustomerName;
            customer.UpdateTime = ChinaTime.Now;
        }

        // 事务 + Serializable 隔离级别，防止并发冲突
        await using var tx = await _db.Database.BeginTransactionAsync(global::System.Data.IsolationLevel.Serializable);

        // 在事务内重新检查冲突
        foreach (var (req, _, endStr) in validatedItems)
        {
            if (req.StaffId == null || req.StaffId <= 0)
                continue;

            var conflict = await _db.ReservationItems
                .Where(ri => ri.TenantId == tenantId
                    && ri.StaffId == req.StaffId
                    && ri.StartTime.CompareTo(endStr) < 0
                    && ri.EndTime.CompareTo(req.StartTime) > 0
                    && ri.Status != 3
                    && ri.Status != 4)
                .Join(_db.Reservations.Where(r => r.TenantId == tenantId
                    && r.AppointmentDate.Date == request.AppointmentDate.Date
                    && r.Status != 3 && r.Status != 4),
                    ri => ri.ReservationId,
                    r => r.Id,
                    (ri, r) => ri)
                .AnyAsync();

            if (conflict)
                return ApiResponse.Error("该时段已被预约", 400);
        }

        var reservation = new Reservation
        {
            TenantId = tenantId,
            StoreId = request.StoreId,
            CustomerId = customer.Id,
            CustomerName = request.CustomerName,
            CustomerPhone = request.CustomerPhone,
            Status = 0,
            AppointmentDate = request.AppointmentDate,
            TotalPrice = totalPrice,
            TotalDuration = totalDuration,
            Remark = request.Remark,
            CreateTime = ChinaTime.Now
        };

        _db.Reservations.Add(reservation);
        await _db.SaveChangesAsync();

        foreach (var (req, serviceItem, endStr) in validatedItems)
        {
            _db.ReservationItems.Add(new ReservationItem
            {
                TenantId = tenantId,
                ReservationId = reservation.Id,
                ServiceItemId = req.ServiceItemId,
                StaffId = req.StaffId,
                StartTime = req.StartTime,
                EndTime = endStr,
                Price = serviceItem.Price,
                Duration = serviceItem.Duration,
                Status = 0,
                CreateTime = ChinaTime.Now
            });
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        // 生成 JWT 实现自动登录
        var (token, customerInfo) = _authService.GenerateCustomerToken(customer, tenant);

        return ApiResponse.Success(new
        {
            reservation.Id,
            Token = token,
            Customer = customerInfo
        }, "预约提交成功，请等待商家确认");
    }

    private static List<string[]> ParseTimeSlots(string? json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "[]")
            return new List<string[]>();

        try
        {
            var list = global::System.Text.Json.JsonSerializer.Deserialize<List<string[]>>(json!);
            return list ?? new List<string[]>();
        }
        catch
        {
            return new List<string[]>();
        }
    }
}

/// <summary>公开预约创建请求（无需登录）</summary>
public class PublicCreateReservationRequest
{
    public long StoreId { get; set; }

    [Required(ErrorMessage = "客户姓名不能为空")]
    [StringLength(50, MinimumLength = 1)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "手机号不能为空")]
    [StringLength(20, MinimumLength = 1)]
    public string CustomerPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "验证码不能为空")]
    [StringLength(10, MinimumLength = 1)]
    public string Code { get; set; } = string.Empty;

    public bool AgreeToTerms { get; set; }

    public DateTime AppointmentDate { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }

    public List<PublicCreateReservationItemRequest> Items { get; set; } = new();
}

public class PublicCreateReservationItemRequest
{
    public long ServiceItemId { get; set; }
    public long? StaffId { get; set; }
    public string StartTime { get; set; } = string.Empty;
}
