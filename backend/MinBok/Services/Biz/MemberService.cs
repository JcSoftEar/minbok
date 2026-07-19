using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class MemberService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;
    private readonly MemberTransactionService _transactionService;

    public MemberService(AppDbContext db, TenantContext tenantContext, MemberTransactionService transactionService)
    {
        _db = db;
        _tenantContext = tenantContext;
        _transactionService = transactionService;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(MemberQuery query)
    {
        var tenantId = TenantId;
        var q = _db.Members.Where(m => m.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Name)) q = q.Where(m => m.Name.Contains(query.Name));
        if (!string.IsNullOrWhiteSpace(query.Phone)) q = q.Where(m => m.Phone.Contains(query.Phone));
        if (query.Level.HasValue) q = q.Where(m => m.Level == query.Level.Value);

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(m => m.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();
        return ApiResponse.SuccessWithTotal(list, total);
    }

    public async Task<ApiResponse> GetById(long id)
    {
        var tenantId = TenantId;
        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id && m.TenantId == tenantId);
        if (member == null) return ApiResponse.Error("会员不存在", 404);

        var cards = await _db.Cards
            .Where(c => c.MemberId == id)
            .OrderByDescending(c => c.CreateTime)
            .ToListAsync();

        return ApiResponse.Success(new
        {
            member.Id,
            member.CustomerId,
            member.Name,
            member.Phone,
            member.Avatar,
            member.Gender,
            member.Level,
            member.Points,
            member.TotalRecharge,
            member.TotalConsume,
            member.TotalPoints,
            member.Remark,
            member.Status,
            member.CreateTime,
            member.LastConsumeTime,
            Cards = cards
        });
    }

    public async Task<ApiResponse> Create(CreateMemberRequest request)
    {
        var tenantId = TenantId;

        if (await _db.Members.AnyAsync(m => m.TenantId == tenantId && m.Phone == request.Phone))
            return ApiResponse.Error($"手机号「{request.Phone}」已是会员", 400);

        if (request.CustomerId.HasValue)
        {
            if (await _db.Members.AnyAsync(m => m.TenantId == tenantId && m.CustomerId == request.CustomerId.Value))
                return ApiResponse.Error("该客户已是会员", 400);
        }

        var member = new Member
        {
            TenantId = tenantId,
            CustomerId = request.CustomerId,
            Name = request.Name,
            Phone = request.Phone,
            Avatar = request.Avatar,
            Gender = request.Gender,
            Level = request.Level,
            Points = request.Points,
            TotalPoints = request.Points,
            Remark = request.Remark,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };
        _db.Members.Add(member);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(member, "新增成功");
    }

    public async Task<ApiResponse> Update(long id, UpdateMemberRequest request)
    {
        var tenantId = TenantId;
        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id && m.TenantId == tenantId);
        if (member == null) return ApiResponse.Error("会员不存在", 404);

        var nameChanged = request.Name != null && request.Name != member.Name;
        var phoneChanged = request.Phone != null && request.Phone != member.Phone;

        if (request.Name != null) member.Name = request.Name;
        if (request.Phone != null) member.Phone = request.Phone;
        if (request.Avatar != null) member.Avatar = request.Avatar;
        if (request.Gender.HasValue) member.Gender = request.Gender.Value;
        if (request.Remark != null) member.Remark = request.Remark;
        if (request.Status.HasValue) member.Status = request.Status.Value;
        member.UpdateTime = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        // Sync back to Customer if linked
        if (member.CustomerId.HasValue && (nameChanged || phoneChanged))
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == member.CustomerId.Value);
            if (customer != null)
            {
                if (request.Name != null) customer.Name = request.Name;
                if (request.Phone != null) customer.Phone = request.Phone;
                customer.UpdateTime = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }

        return ApiResponse.Success(null, "更新成功");
    }

    public async Task<ApiResponse> Delete(long id)
    {
        var tenantId = TenantId;
        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id && m.TenantId == tenantId);
        if (member == null) return ApiResponse.Error("会员不存在", 404);

        var activeCards = await _db.Cards.CountAsync(c => c.MemberId == id && c.Status == 1);
        if (activeCards > 0)
            return ApiResponse.Error($"有 {activeCards} 张正常状态的卡，无法删除", 400);

        member.Status = 0;
        member.UpdateTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return ApiResponse.Success(null, "已禁用");
    }

    public async Task<ApiResponse> ConvertFromCustomer(ConvertMemberRequest request)
    {
        var tenantId = TenantId;
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId && c.TenantId == tenantId);
        if (customer == null) return ApiResponse.Error("客户不存在", 404);

        if (await _db.Members.AnyAsync(m => m.TenantId == tenantId && m.CustomerId == request.CustomerId))
            return ApiResponse.Error("该客户已是会员", 400);

        if (await _db.Members.AnyAsync(m => m.TenantId == tenantId && m.Phone == customer.Phone))
            return ApiResponse.Error($"手机号「{customer.Phone}」已是会员", 400);

        var member = new Member
        {
            TenantId = tenantId,
            CustomerId = customer.Id,
            Name = customer.Name,
            Phone = customer.Phone,
            Avatar = customer.Avatar,
            Gender = customer.Gender,
            Level = request.Level,
            Points = 0,
            TotalPoints = 0,
            Remark = request.Remark,
            Status = 1,
            CreateTime = DateTime.UtcNow
        };
        _db.Members.Add(member);
        await _db.SaveChangesAsync();
        return ApiResponse.Success(member, "转换成功");
    }

    public async Task<ApiResponse> AdjustPoints(long id, AdjustPointsRequest request)
    {
        var tenantId = TenantId;
        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id && m.TenantId == tenantId);
        if (member == null) return ApiResponse.Error("会员不存在", 404);

        if (request.Delta == 0) return ApiResponse.Error("积分变动不能为 0", 400);

        member.Points += request.Delta;
        if (request.Delta > 0) member.TotalPoints += request.Delta;
        member.UpdateTime = DateTime.UtcNow;

        _db.MemberTransactions.Add(new MemberTransaction
        {
            TenantId = tenantId,
            MemberId = member.Id,
            Type = 4,
            Amount = 0,
            Points = request.Delta,
            BalanceBefore = 0,
            BalanceAfter = 0,
            CountBefore = 0,
            CountAfter = 0,
            Remark = request.Remark ?? "手动调整积分",
            CreateTime = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return ApiResponse.Success(new { member.Points, member.TotalPoints }, "调整成功");
    }

    public async Task<ApiResponse> AdjustLevel(long id, AdjustLevelRequest request)
    {
        var tenantId = TenantId;
        var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id && m.TenantId == tenantId);
        if (member == null) return ApiResponse.Error("会员不存在", 404);

        var level = await _db.MemberLevels.FirstOrDefaultAsync(l => l.TenantId == tenantId && l.Sort == request.Level && l.Status == 1);
        if (level == null) return ApiResponse.Error($"等级 {request.Level} 不存在或已禁用", 404);

        var oldLevel = member.Level;
        member.Level = request.Level;
        member.UpdateTime = DateTime.UtcNow;

        if (level.GiftPoints > 0 && request.Level > oldLevel)
        {
            member.Points += level.GiftPoints;
            member.TotalPoints += level.GiftPoints;

            _db.MemberTransactions.Add(new MemberTransaction
            {
                TenantId = tenantId,
                MemberId = member.Id,
                Type = 6,
                Amount = 0,
                Points = level.GiftPoints,
                BalanceBefore = 0,
                BalanceAfter = 0,
                CountBefore = 0,
                CountAfter = 0,
                Remark = request.Remark ?? $"手动升级至 {level.Name} 赠送积分",
                CreateTime = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Success(new { member.Level, member.Points }, "调整成功");
    }

    public async Task<ApiResponse> GetTransactions(long memberId, MemberTransactionQuery query)
    {
        query.MemberId = memberId;
        return await _transactionService.GetList(query);
    }
}
