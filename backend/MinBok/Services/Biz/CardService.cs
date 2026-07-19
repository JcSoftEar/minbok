using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class CardService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;
    private readonly MemberTransactionService _transactionService;

    public CardService(AppDbContext db, TenantContext tenantContext, MemberTransactionService transactionService)
    {
        _db = db;
        _tenantContext = tenantContext;
        _transactionService = transactionService;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(CardQuery query)
    {
        var tenantId = TenantId;
        var q = _db.Cards.Where(c => c.TenantId == tenantId);

        if (query.MemberId.HasValue) q = q.Where(c => c.MemberId == query.MemberId.Value);
        if (!string.IsNullOrWhiteSpace(query.CardNo)) q = q.Where(c => c.CardNo.Contains(query.CardNo));
        if (query.CardType.HasValue) q = q.Where(c => c.CardType == query.CardType.Value);
        if (query.Status.HasValue) q = q.Where(c => c.Status == query.Status.Value);

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(c => c.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();
        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> GetById(long id)
    {
        var tenantId = TenantId;
        var card = await _db.Cards.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (card == null) return ApiResponse.Error("会员卡不存在", 404);
        return ApiResponse.Success(card);
    }

    public async Task<ApiResponse> Create(CreateCardRequest request)
    {
        var tenantId = TenantId;
        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == request.MemberId && m.TenantId == tenantId);
        if (member == null) return ApiResponse.Error("会员不存在", 404);

        if (await _db.Cards.AnyAsync(c => c.TenantId == tenantId && c.CardNo == request.CardNo))
            return ApiResponse.Error("卡号已存在", 400);

        var card = new Card
        {
            TenantId = tenantId,
            MemberId = request.MemberId,
            CardNo = request.CardNo,
            CardType = request.CardType,
            Discount = request.Discount,
            ExpireTime = request.ExpireTime,
            Remark = request.Remark,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };

        if (request.CardType == 0)
        {
            card.Balance = request.Balance;
            card.InitialBalance = request.Balance;
        }
        else
        {
            card.RemainCount = request.RemainCount;
            card.InitialCount = request.RemainCount;
        }

        _db.Cards.Add(card);
        await _db.SaveChangesAsync();

        if (request.GiftPoints > 0)
        {
            await GrantGiftPoints(member, card.Id, request.GiftPoints, "发卡赠送积分", null);
        }

        return ApiResponse.Success(card, "发卡成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateCardRequest request)
    {
        var tenantId = TenantId;
        var card = await _db.Cards.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (card == null) return ApiResponse.Error("会员卡不存在", 404);

        if (request.Discount.HasValue) card.Discount = request.Discount.Value;
        if (request.ExpireTime.HasValue) card.ExpireTime = request.ExpireTime.Value;
        if (request.Remark != null) card.Remark = request.Remark;
        if (request.Status.HasValue) card.Status = request.Status.Value;
        card.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "更新成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var card = await _db.Cards.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (card == null) return ApiResponse.Error("会员卡不存在", 404);

        if (card.Status == 1)
            return ApiResponse.Error("请先禁用或作废此卡再删除", 400);

        _db.Cards.Remove(card);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "删除成功");
    }

    public async Task<ApiResponse> Recharge(long id, RechargeCardRequest request)
    {
        var tenantId = TenantId;
        var card = await _db.Cards.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (card == null) return ApiResponse.Error("会员卡不存在", 404);

        if (card.CardType != 0)
            return ApiResponse.Error("仅储值卡可充值", 400);
        if (card.Status != 1)
            return ApiResponse.Error("卡状态异常，无法充值", 400);
        if (request.Amount <= 0)
            return ApiResponse.Error("充值金额必须大于 0", 400);

        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == card.MemberId);
        if (member == null) return ApiResponse.Error("会员不存在", 404);

        var balanceBefore = card.Balance;
        card.Balance += request.Amount;
        card.LastUseTime = DateTime.UtcNow;
        card.UpdateTime = DateTime.UtcNow;

        member.TotalRecharge += request.Amount;
        member.UpdateTime = DateTime.UtcNow;

        _db.MemberTransactions.Add(new MemberTransaction
        {
            TenantId = tenantId,
            MemberId = member.Id,
            CardId = card.Id,
            Type = 1,
            Amount = request.Amount,
            Points = 0,
            BalanceBefore = balanceBefore,
            BalanceAfter = card.Balance,
            CountBefore = 0,
            CountAfter = 0,
            Remark = request.Remark ?? "充值",
            CreateTime = DateTime.UtcNow
        });

        if (request.GiftPoints > 0)
        {
            await GrantGiftPoints(member, card.Id, request.GiftPoints, "充值赠送积分", null);
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Success(new { card.Balance }, "充值成功");
    }

    public async Task<ApiResponse> Consume(long id, ConsumeCardRequest request)
    {
        var tenantId = TenantId;
        var card = await _db.Cards.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (card == null) return ApiResponse.Error("会员卡不存在", 404);

        if (card.Status != 1)
            return ApiResponse.Error("卡状态异常", 400);
        if (card.ExpireTime.HasValue && card.ExpireTime.Value < DateTime.UtcNow)
            return ApiResponse.Error("卡已过期", 400);
        if (request.Amount <= 0)
            return ApiResponse.Error("消费金额必须大于 0", 400);

        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == card.MemberId);
        if (member == null) return ApiResponse.Error("会员不存在", 404);

        var balanceBefore = card.Balance;
        var countBefore = card.RemainCount;

        if (card.CardType == 0)
        {
            if (card.Balance < request.Amount)
                return ApiResponse.Error($"余额不足（当前余额 {card.Balance}）", 400);
            card.Balance -= request.Amount;
        }
        else
        {
            if (card.RemainCount <= 0)
                return ApiResponse.Error("次数不足", 400);
            card.RemainCount -= 1;
        }

        card.LastUseTime = DateTime.UtcNow;
        card.UpdateTime = DateTime.UtcNow;

        var earnPoints = (long)request.Amount;
        member.TotalConsume += request.Amount;
        member.TotalPoints += earnPoints;
        member.Points += earnPoints;
        member.LastConsumeTime = DateTime.UtcNow;
        member.UpdateTime = DateTime.UtcNow;

        _db.MemberTransactions.Add(new MemberTransaction
        {
            TenantId = tenantId,
            MemberId = member.Id,
            CardId = card.Id,
            ReservationId = request.ReservationId,
            Type = 2,
            Amount = request.Amount,
            Points = earnPoints,
            BalanceBefore = balanceBefore,
            BalanceAfter = card.Balance,
            CountBefore = countBefore,
            CountAfter = card.RemainCount,
            Remark = request.Remark ?? "会员卡消费",
            CreateTime = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        await EvaluateLevelAsync(member);

        return ApiResponse.Success(new
        {
            card.Balance,
            card.RemainCount,
            member.Points,
            member.Level
        }, "消费成功");
    }

    public async Task<ApiResponse> Refund(long id, RefundCardRequest request)
    {
        var tenantId = TenantId;
        var card = await _db.Cards.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId);
        if (card == null) return ApiResponse.Error("会员卡不存在", 404);

        if (request.Amount <= 0)
            return ApiResponse.Error("退款金额必须大于 0", 400);

        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == card.MemberId);
        if (member == null) return ApiResponse.Error("会员不存在", 404);

        var balanceBefore = card.Balance;
        var countBefore = card.RemainCount;
        var refundPoints = (long)request.Amount;

        if (card.CardType == 0)
        {
            card.Balance += request.Amount;
        }
        else
        {
            card.RemainCount += 1;
        }

        card.UpdateTime = DateTime.UtcNow;
        member.TotalConsume -= request.Amount;
        member.Points -= refundPoints;
        member.TotalPoints -= refundPoints;
        member.UpdateTime = DateTime.UtcNow;

        _db.MemberTransactions.Add(new MemberTransaction
        {
            TenantId = tenantId,
            MemberId = member.Id,
            CardId = card.Id,
            ReservationId = request.ReservationId,
            Type = 3,
            Amount = request.Amount,
            Points = -refundPoints,
            BalanceBefore = balanceBefore,
            BalanceAfter = card.Balance,
            CountBefore = countBefore,
            CountAfter = card.RemainCount,
            Remark = request.Remark ?? "退款",
            CreateTime = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return ApiResponse.Success(new
        {
            card.Balance,
            card.RemainCount,
            member.Points
        }, "退款成功");
    }

    /// <summary>
    /// 发卡/充值赠送积分（Type=5），不影响消费金额
    /// </summary>
    private async Task GrantGiftPoints(Member member, long cardId, long giftPoints, string remark, long? reservationId)
    {
        member.Points += giftPoints;
        member.TotalPoints += giftPoints;
        member.UpdateTime = DateTime.UtcNow;

        _db.MemberTransactions.Add(new MemberTransaction
        {
            TenantId = member.TenantId,
            MemberId = member.Id,
            CardId = cardId,
            ReservationId = reservationId,
            Type = 5,
            Amount = 0,
            Points = giftPoints,
            BalanceBefore = 0,
            BalanceAfter = 0,
            CountBefore = 0,
            CountAfter = 0,
            Remark = remark,
            CreateTime = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// 根据 TotalPoints 自动升级会员等级，达到更高等级阈值时升级并赠送积分
    /// </summary>
    private async Task EvaluateLevelAsync(Member member)
    {
        var levels = await _db.MemberLevels
            .Where(l => l.TenantId == member.TenantId && l.Status == 1)
            .OrderByDescending(l => l.MinPoints)
            .ToListAsync();

        if (levels.Count == 0) return;

        var target = levels.FirstOrDefault(l => member.TotalPoints >= l.MinPoints);
        if (target == null) return;

        if (member.Level >= target.Sort) return;

        member.Level = target.Sort;
        member.UpdateTime = DateTime.UtcNow;

        if (target.GiftPoints > 0)
        {
            member.Points += target.GiftPoints;
            member.TotalPoints += target.GiftPoints;

            _db.MemberTransactions.Add(new MemberTransaction
            {
                TenantId = member.TenantId,
                MemberId = member.Id,
                CardId = null,
                Type = 6,
                Amount = 0,
                Points = target.GiftPoints,
                BalanceBefore = 0,
                BalanceAfter = 0,
                CountBefore = 0,
                CountAfter = 0,
                Remark = $"升级至 {target.Name} 赠送积分",
                CreateTime = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();
    }
}
