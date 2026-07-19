using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Biz;

public class MemberTransactionService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public MemberTransactionService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetList(MemberTransactionQuery query)
    {
        var tenantId = TenantId;
        var q = _db.MemberTransactions.Where(t => t.TenantId == tenantId);

        if (query.MemberId.HasValue) q = q.Where(t => t.MemberId == query.MemberId.Value);
        if (query.CardId.HasValue) q = q.Where(t => t.CardId == query.CardId.Value);
        if (query.ReservationId.HasValue) q = q.Where(t => t.ReservationId == query.ReservationId.Value);
        if (query.Type.HasValue) q = q.Where(t => t.Type == query.Type.Value);
        if (query.StartTime.HasValue) q = q.Where(t => t.CreateTime >= query.StartTime.Value);
        if (query.EndTime.HasValue) q = q.Where(t => t.CreateTime <= query.EndTime.Value);

        var total = await q.CountAsync();
        var list = await q
            .OrderByDescending(t => t.CreateTime)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();
        return ApiResponse.SuccessWithTotal(list, total);
    }
}
