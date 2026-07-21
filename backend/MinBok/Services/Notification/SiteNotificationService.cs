using MinBok.Common;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services.Notification;

public class SiteNotificationService
{
    private readonly AppDbContext _db;

    public SiteNotificationService(AppDbContext db)
    {
        _db = db;
    }

    public async Task SendToAdmin(long adminId, string title, string content, string bizType, long? bizId = null)
    {
        var message = new AdminMessage
        {
            AdminId = adminId,
            Title = title,
            Content = content,
            IsRead = 0,
            BizType = bizType,
            BizId = bizId,
            CreatedAt = ChinaTime.Now,
        };
        _db.AdminMessages.Add(message);
        await _db.SaveChangesAsync();
    }

    public async Task SendToAllAdmins(string title, string content, string bizType, long? bizId = null)
    {
        var adminIds = _db.Users
            .Where(u => u.Status == 1)
            .Select(u => u.Id)
            .ToList();

        foreach (var adminId in adminIds)
        {
            var message = new AdminMessage
            {
                AdminId = adminId,
                Title = title,
                Content = content,
                IsRead = 0,
                BizType = bizType,
                BizId = bizId,
                CreatedAt = ChinaTime.Now,
            };
            _db.AdminMessages.Add(message);
        }
        await _db.SaveChangesAsync();
    }

    public async Task NotifyNewRegistration(string tenantName, string contactName, string contactPhone, long tenantId)
    {
        var title = "新租户注册通知";
        var content = $"新租户注册申请\n\n商户名称：{tenantName}\n联系人：{contactName}\n联系电话：{contactPhone}\n状态：待审批\n\n请前往管理后台 → 租户审批 进行处理。";
        await SendToAllAdmins(title, content, "tenant_approval", tenantId);
    }
}