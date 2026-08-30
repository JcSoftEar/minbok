using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;
using MinBok.Services.Client;
using MinBok.Services.System;

namespace MinBok.Controllers.Client;

[ApiController]
[Route("api/v1/client/booking")]
[Authorize]
public class ClientBookingController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ClientAuthService _authService;
    private readonly RedisService _redis;
    private readonly ILogger<ClientBookingController> _logger;

    public ClientBookingController(AppDbContext db, ClientAuthService authService, RedisService redis, ILogger<ClientBookingController> logger)
    {
        _db = db;
        _authService = authService;
        _redis = redis;
        _logger = logger;
    }

    /// <summary>
    /// 已登录客户提交预约（更换手机号需验证码）
    /// </summary>
    [HttpPost("reservation")]
    public async Task<ApiResponse> CreateReservation([FromBody] ClientCreateReservationRequest request)
    {
        var customerId = GetCustomerId();
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == customerId);
        if (customer == null)
            return ApiResponse.Error("客户不存在", 404);

        var tenantId = customer.TenantId;

        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId && t.Status == 1);
        if (tenant == null)
            return ApiResponse.Error("商家不存在或未启用", 404);

        if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < ChinaTime.Now)
            return ApiResponse.Error($"商家套餐已于 {tenant.PackageExpireTime.Value:yyyy-MM-dd} 到期", 410);

        if (request.Items.Count == 0)
            return ApiResponse.Error("请至少选择一个服务项目", 400);

        // 月预约数限制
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
        var validatedItems = new List<(ClientCreateReservationItemRequest req, ServiceItem serviceItem, string endTime)>();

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

        // 如果提供了新手机号且与当前不同，验证短信验证码
        var newPhone = !string.IsNullOrWhiteSpace(request.CustomerPhone) ? request.CustomerPhone.Trim() : null;
        if (newPhone != null && newPhone != customer.Phone)
        {
            if (string.IsNullOrWhiteSpace(request.Code))
                return ApiResponse.Error("更换手机号需要验证码", 400);

            try
            {
                var codeKey = $"booking:code:{tenantId}:{newPhone}";
                var stored = await _redis.GetAsync(codeKey);
                if (string.IsNullOrEmpty(stored) || stored != request.Code)
                    return ApiResponse.Error("验证码错误或已过期", 400);
                await _redis.DeleteAsync(codeKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Redis 验证码校验失败，TenantId: {TenantId}, Phone: {Phone}", tenantId, newPhone);
                return ApiResponse.Error("系统繁忙，请稍后重试", 500);
            }

            // 更新客户手机号
            customer.Phone = newPhone;
            customer.UpdateTime = ChinaTime.Now;
        }

        // 更新客户姓名
        var newName = !string.IsNullOrWhiteSpace(request.CustomerName) ? request.CustomerName.Trim() : null;
        if (newName != null && newName != customer.Name)
        {
            customer.Name = newName;
            customer.UpdateTime = ChinaTime.Now;
        }

        // 事务 + Serializable 隔离级别，防止并发冲突
        await using var tx = await _db.Database.BeginTransactionAsync(global::System.Data.IsolationLevel.Serializable);

        // 冲突检测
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
            CustomerName = customer.Name,
            CustomerPhone = customer.Phone,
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

        // 生成新 token 续期
        var (token, customerInfo) = _authService.GenerateCustomerToken(customer, tenant);

        return ApiResponse.Success(new
        {
            reservation.Id,
            Token = token,
            Customer = customerInfo
        }, "预约提交成功，请等待商家确认");
    }

    private long GetCustomerId()
    {
        var claim = User.FindFirst("client_id");
        if (claim == null || !long.TryParse(claim.Value, out var id))
            throw new InvalidOperationException("Client ID not found in token");
        return id;
    }
}