using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.Models;
using MinBok.Services.Client;

namespace MinBok.BackgroundServices;

public class ReminderBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReminderBackgroundService> _logger;

    public ReminderBackgroundService(IServiceScopeFactory scopeFactory, ILogger<ReminderBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("预约提醒后台服务已启动");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessRemindersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "预约提醒扫描异常");
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }

    private async Task ProcessRemindersAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var notifyService = scope.ServiceProvider.GetRequiredService<WechatNotifyService>();

        var now = ChinaTime.Now;
        var today = now.Date;

        // 预约时间在当前时间 25-35 分钟后
        var targetStart = now.AddMinutes(25);
        var targetEnd = now.AddMinutes(35);

        // 查询当天已确认且未发送提醒的预约
        var reservations = await db.Reservations
            .Include(r => r.ReservationItems)
            .Where(r => r.Status == 1
                && !r.ReminderSent
                && r.AppointmentDate >= today
                && r.AppointmentDate < today.AddDays(1))
            .ToListAsync(ct);

        foreach (var reservation in reservations)
        {
            // 检查是否有项目的时间在目标范围内
            var targetItem = reservation.ReservationItems?
                .FirstOrDefault(i => IsTimeInRange(i.StartTime, reservation.AppointmentDate, targetStart, targetEnd));

            if (targetItem == null)
                continue;

            // 获取客户 OpenId
            var customer = await db.Customers
                .Where(c => c.Id == reservation.CustomerId && c.TenantId == reservation.TenantId)
                .FirstOrDefaultAsync(ct);

            if (customer == null || string.IsNullOrEmpty(customer.OpenId))
                continue;

            // 获取服务名称
            var serviceItem = await db.ServiceItems
                .Where(s => s.Id == targetItem.ServiceItemId)
                .Select(s => s.Name)
                .FirstOrDefaultAsync(ct);

            var serviceName = serviceItem ?? "未知服务";

            // 发送提醒
            var success = await notifyService.SendBookingRemindAsync(
                customer.OpenId,
                reservation.CustomerName,
                serviceName,
                reservation.AppointmentDate,
                targetItem.StartTime);

            if (success)
            {
                reservation.ReminderSent = true;
                await db.SaveChangesAsync(ct);
                _logger.LogInformation("预约提醒已发送 ReservationId={Id} OpenId={OpenId}", reservation.Id, customer.OpenId);
            }
        }
    }

    private static bool IsTimeInRange(string startTime, DateTime appointmentDate, DateTime targetStart, DateTime targetEnd)
    {
        if (!TimeOnly.TryParse(startTime, out var time))
            return false;

        var slotDateTime = appointmentDate.Date.Add(time.ToTimeSpan());
        return slotDateTime >= targetStart && slotDateTime <= targetEnd;
    }
}