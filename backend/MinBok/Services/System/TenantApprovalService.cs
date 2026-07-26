using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;
using MinBok.Services.Notification;

namespace MinBok.Services.System;

public class TenantApprovalService
{
    private readonly AppDbContext _db;
    private readonly NotificationDispatcher _notificationDispatcher;
    private readonly SiteNotificationService _siteNotificationService;
    private readonly TenantPermService _tenantPermService;
    private readonly ILogger<TenantApprovalService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public TenantApprovalService(
        AppDbContext db,
        NotificationDispatcher notificationDispatcher,
        SiteNotificationService siteNotificationService,
        TenantPermService tenantPermService,
        ILogger<TenantApprovalService> logger,
        IServiceScopeFactory scopeFactory)
    {
        _db = db;
        _notificationDispatcher = notificationDispatcher;
        _siteNotificationService = siteNotificationService;
        _tenantPermService = tenantPermService;
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    public async Task<ApiResponse> GetList(TenantApprovalQuery query)
    {
        var q = _db.Tenants.AsQueryable();

        if (query.Status.HasValue)
            q = q.Where(t => t.Status == query.Status.Value);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
            q = q.Where(t => t.TenantName.Contains(query.Keyword) || t.ContactName.Contains(query.Keyword));

        bool descending = query.SortOrder?.ToLower() != "asc";
        q = (query.SortBy?.ToLower()) switch
        {
            "tenantname" => descending ? q.OrderByDescending(t => t.TenantName) : q.OrderBy(t => t.TenantName),
            "status" => descending ? q.OrderByDescending(t => t.Status) : q.OrderBy(t => t.Status),
            _ => descending ? q.OrderByDescending(t => t.CreateTime) : q.OrderBy(t => t.CreateTime),
        };

        var total = await q.CountAsync();
        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(t => new TenantApprovalListItem
            {
                Id = t.Id,
                TenantName = t.TenantName,
                ContactName = t.ContactName,
                ContactPhone = t.ContactPhone,
                ContactEmail = null,
                StoreName = null,
                IndustryType = t.IndustryType,
                RegisteredAt = t.CreateTime,
                Status = t.Status,
                StatusText = t.Status == 1 ? "已通过" : t.Status == -1 ? "已驳回" : t.Status == 2 ? "封禁" : "待审",
                ApproverName = null,
                ApprovalTime = t.ApprovalTime,
                RejectReason = null,
            })
            .ToListAsync();

        // Batch load latest approval records and admin users
        var processedIds = items.Where(i => i.Status == -1 || i.Status == 1).Select(i => i.Id).ToList();
        if (processedIds.Count != 0)
        {
            // Get latest record per tenant in one query
            var latestRecords = await _db.TenantApprovalRecords
                .Where(r => processedIds.Contains(r.TenantId))
                .GroupBy(r => r.TenantId)
                .Select(g => g.OrderByDescending(r => r.CreatedAt).First())
                .ToListAsync();

            var recordMap = latestRecords.ToDictionary(r => r.TenantId);
            var adminIds = latestRecords.Select(r => r.OperatorId).Distinct().ToList();
            var admins = await _db.Users.Where(u => adminIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            foreach (var item in items)
            {
                if (recordMap.TryGetValue(item.Id, out var record))
                {
                    item.RejectReason = record.Reason;
                    if (admins.TryGetValue(record.OperatorId, out var admin))
                        item.ApproverName = admin.Nickname;
                }
            }
        }

        return ApiResponse.SuccessWithTotal(items, total);
    }

    public async Task<ApiResponse> Approve(long tenantId, ApproveRequest request, long operatorId)
    {
        if (request.Action != 1 && request.Action != 2)
            return ApiResponse.Error("无效的审批动作", 422);

        if (request.Action == 2 && string.IsNullOrWhiteSpace(request.Reason))
            return ApiResponse.Error("驳回时请填写驳回原因", 422);

        if (!string.IsNullOrWhiteSpace(request.Reason) && request.Reason.Length > 500)
            return ApiResponse.Error("原因不能超过500字", 422);

        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        if (tenant.Status != 0)
            return ApiResponse.Error("该租户当前状态不允许审批操作", 400);

        // Update tenant status + insert approval record (same transaction)
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            tenant.Status = request.Action == 1 ? (sbyte)1 : (sbyte)-1;
            tenant.ApproverId = operatorId;
            tenant.ApprovalTime = ChinaTime.Now;

            var record = new TenantApprovalRecord
            {
                TenantId = tenantId,
                Action = request.Action,
                OperatorId = operatorId,
                Reason = request.Reason,
                CreatedAt = ChinaTime.Now,
            };
            _db.TenantApprovalRecords.Add(record);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            // 审批通过后，如果租户没有权限则从套餐分配
            if (request.Action == 1 && tenant.PackageId > 0)
            {
                var existingPerms = await _db.TenantPerms
                    .AnyAsync(tp => tp.TenantId == tenantId);
                if (!existingPerms)
                {
                    await _tenantPermService.CopyFromPackage(tenantId, tenant.PackageId);
                }
            }

            // 审批通知（独立 scope，避免 DbContext 并发冲突）
            _ = Task.Run(async () =>
            {
                using var scope = _scopeFactory.CreateScope();
                var notificationDispatcher = scope.ServiceProvider.GetRequiredService<NotificationDispatcher>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<TenantApprovalService>>();
                await SendNotificationAsync(notificationDispatcher, logger, tenant, record, request.Action, request.Reason);
            });
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            _logger.LogError(ex, "审批操作事务失败, TenantId={TenantId}", tenantId);
            return ApiResponse.Error("审批操作失败，请重试");
        }

        return ApiResponse.Success(null, "操作成功");
    }

    public async Task<ApiResponse> GetHistory(long tenantId)
    {
        var tenant = await _db.Tenants.FindAsync(tenantId);
        if (tenant == null)
            return ApiResponse.Error("租户不存在", 404);

        var records = await _db.TenantApprovalRecords
            .Where(r => r.TenantId == tenantId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        // Batch load admin users
        var adminIds = records.Select(r => r.OperatorId).Distinct().ToList();
        var admins = await _db.Users.Where(u => adminIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

        var items = records.Select(r => new ApprovalRecordItem
        {
            Id = r.Id,
            Action = r.Action,
            ActionText = r.Action == 1 ? "通过" : "驳回",
            OperatorName = admins.TryGetValue(r.OperatorId, out var admin) ? admin.Nickname : "未知",
            Reason = r.Reason,
            CreatedAt = r.CreatedAt,
        }).ToList();

        return ApiResponse.Success(new ApprovalHistoryResponse
        {
            TenantId = tenant.Id,
            TenantName = tenant.TenantName,
            CurrentStatus = tenant.Status,
            ApprovalRecords = items,
        });
    }

    public async Task<ApiResponse> GetCounts()
    {
        var pending = await _db.Tenants.CountAsync(t => t.Status == 0);
        var approved = await _db.Tenants.CountAsync(t => t.Status == 1);
        var rejected = await _db.Tenants.CountAsync(t => t.Status == -1);

        return ApiResponse.Success(new ApprovalCountsResponse
        {
            Pending = pending,
            Approved = approved,
            Rejected = rejected,
        });
    }

    private static async Task SendNotificationAsync(
        NotificationDispatcher notificationDispatcher,
        ILogger logger,
        Models.Tenant tenant,
        TenantApprovalRecord record,
        byte action,
        string? reason)
    {
        try
        {
            // Send SMS
            var smsContent = action == 1
                ? $"【MinBok】尊敬的{tenant.ContactName}，您的商户\"{tenant.TenantName}\"已通过审核，账号已开通。请前往登录系统。如有疑问请联系客服。"
                : $"【MinBok】尊敬的{tenant.ContactName}，您的商户\"{tenant.TenantName}\"注册申请未通过审核。原因：{reason}。如有疑问请联系客服。";

            _ = notificationDispatcher.DispatchAsync(new NotificationMessage
            {
                To = tenant.ContactPhone,
                Title = action == 1 ? "账号已开通通知" : "注册申请审核结果",
                Body = smsContent,
                Channel = 1,
                TenantId = tenant.Id,
                ApprovalId = record.Id,
            });

            // 邮件发送暂时移除 - 没有邮箱字段
            // Send email to contact (disabled - no email field)
            // _ = notificationDispatcher.DispatchAsync(new NotificationMessage
            // {
            //     To = tenant.ContactPhone,
            //     Title = action == 1 ? "账号已开通通知" : "注册申请审核结果",
            //     Body = action == 1
            //         ? $"尊敬的{tenant.ContactName}，\n\n您的商户\"{tenant.TenantName}\"已通过平台审核，账号现已开通。\n\n如有任何问题，请联系平台客服。\n\n— MinBok 团队"
            //         : $"尊敬的{tenant.ContactName}，\n\n很抱歉，您的商户\"{tenant.TenantName}\"注册申请未通过审核。\n\n驳回原因：{reason}\n\n如需修改后重新提交，请重新注册。\n\n— MinBok 团队",
            //     Channel = 2,
            //     TenantId = tenant.Id,
            //     ApprovalId = record.Id,
            // });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "发送审批通知失败, TenantId={TenantId}", tenant.Id);
        }
    }
}