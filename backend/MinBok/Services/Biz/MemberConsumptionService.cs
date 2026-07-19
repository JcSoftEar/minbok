using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.Models;

namespace MinBok.Services.Biz;

/// <summary>
/// 预约完成时的会员消费 hook 封装。
/// 自动累加积分和累计消费，写 Type=2 流水；不自动扣卡余额（保留人工确认）。
/// </summary>
public class MemberConsumptionService
{
    private readonly AppDbContext _db;

    public MemberConsumptionService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 在事务中由 ReservationService.Complete 调用。
    /// 不会单独 SaveChanges，由调用方统一提交。
    /// </summary>
    public async Task OnReservationCompletedAsync(Reservation reservation, long? operatorId, string? operatorName)
    {
        if (reservation.CustomerId == null || reservation.TotalPrice <= 0)
            return;

        var member = await _db.Members
            .FirstOrDefaultAsync(m => m.CustomerId == reservation.CustomerId && m.TenantId == reservation.TenantId);
        if (member == null) return;

        if (member.Status != 1) return;

        var earnPoints = (long)reservation.TotalPrice;
        member.TotalConsume += reservation.TotalPrice;
        member.TotalPoints += earnPoints;
        member.Points += earnPoints;
        member.LastConsumeTime = DateTime.UtcNow;
        member.UpdateTime = DateTime.UtcNow;

        _db.MemberTransactions.Add(new MemberTransaction
        {
            TenantId = reservation.TenantId,
            MemberId = member.Id,
            CardId = null,
            ReservationId = reservation.Id,
            Type = 2,
            Amount = reservation.TotalPrice,
            Points = earnPoints,
            BalanceBefore = 0,
            BalanceAfter = 0,
            CountBefore = 0,
            CountAfter = 0,
            OperatorId = operatorId,
            OperatorName = operatorName,
            Remark = "预约消费自动累计积分",
            CreateTime = DateTime.UtcNow
        });

        // Auto upgrade level
        var levels = await _db.MemberLevels
            .Where(l => l.TenantId == member.TenantId && l.Status == 1)
            .OrderByDescending(l => l.MinPoints)
            .ToListAsync();

        if (levels.Count == 0) return;

        var target = levels.FirstOrDefault(l => member.TotalPoints >= l.MinPoints);
        if (target == null || member.Level >= target.Sort) return;

        member.Level = target.Sort;

        if (target.GiftPoints > 0)
        {
            member.Points += target.GiftPoints;
            member.TotalPoints += target.GiftPoints;

            _db.MemberTransactions.Add(new MemberTransaction
            {
                TenantId = member.TenantId,
                MemberId = member.Id,
                Type = 6,
                Amount = 0,
                Points = target.GiftPoints,
                BalanceBefore = 0,
                BalanceAfter = 0,
                CountBefore = 0,
                CountAfter = 0,
                OperatorId = operatorId,
                OperatorName = operatorName,
                Remark = $"升级至 {target.Name} 赠送积分",
                CreateTime = DateTime.UtcNow
            });
        }
    }
}
