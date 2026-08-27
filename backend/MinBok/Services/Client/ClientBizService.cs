using Microsoft.EntityFrameworkCore;
using MinBok.Common;
using MinBok.Data;
using MinBok.DTOs;
using MinBok.Models;

namespace MinBok.Services.Client;

public class ClientBizService
{
    private readonly AppDbContext _db;
    private readonly TenantContext _tenantContext;

    public ClientBizService(AppDbContext db, TenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    private long TenantId => _tenantContext.GetRequiredTenantId();

    public async Task<ApiResponse> GetTenantInfo()
    {
        var tenant = await _db.Tenants.AsNoTracking().FirstOrDefaultAsync(t => t.Id == TenantId);
        if (tenant == null)
            return ApiResponse.Error("商家不存在", 404);

        return ApiResponse.Success(new ClientTenantInfo
        {
            Id = tenant.Id,
            Name = tenant.TenantName,
            Logo = null,
            ContactPhone = tenant.ContactPhone,
            ContactWechat = null,
            Theme = tenant.Theme
        });
    }

    public async Task<ApiResponse> GetStores()
    {
        var list = await _db.Stores
            .AsNoTracking()
            .Where(s => s.TenantId == TenantId && s.Status == 1)
            .OrderBy(s => s.Id)
            .Select(s => new
            {
                s.Id,
                s.StoreName,
                s.ContactName,
                s.ContactPhone,
                s.Address,
                s.BusinessHours
            })
            .ToListAsync();

        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> GetStoreDetail(long id)
    {
        var store = await _db.Stores
            .AsNoTracking()
            .Where(s => s.Id == id && s.TenantId == TenantId && s.Status == 1)
            .Select(s => new
            {
                s.Id,
                s.StoreName,
                s.ContactName,
                s.ContactPhone,
                s.Address,
                s.BusinessHours
            })
            .FirstOrDefaultAsync();

        if (store == null)
            return ApiResponse.Error("门店不存在", 404);

        return ApiResponse.Success(store);
    }

    public async Task<ApiResponse> GetCategories()
    {
        var list = await _db.ServiceCategories
            .AsNoTracking()
            .Where(c => c.TenantId == TenantId && c.Status == 1)
            .OrderBy(c => c.Sort)
            .Select(c => new { c.Id, c.Name, c.Sort })
            .ToListAsync();

        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> GetServiceItems(long? categoryId, long? storeId)
    {
        var q = _db.ServiceItems
            .AsNoTracking()
            .Where(s => s.TenantId == TenantId && s.Status == 1);

        if (categoryId.HasValue)
            q = q.Where(s => s.CategoryId == categoryId.Value);

        if (storeId.HasValue)
        {
            q = q.Where(s => _db.StoreServiceItems
                .Any(ssi => ssi.ServiceItemId == s.Id && ssi.StoreId == storeId.Value && ssi.Status == 1));
        }

        var list = await q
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

        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> GetStaff(long? storeId)
    {
        var q = _db.Staff
            .AsNoTracking()
            .Where(s => s.TenantId == TenantId && s.Status == 1);

        if (storeId.HasValue)
            q = q.Where(s => s.StoreId == storeId.Value);

        var list = await q
            .OrderBy(s => s.Id)
            .Select(s => new
            {
                s.Id,
                s.StoreId,
                s.Name,
                s.Avatar,
                s.Title,
                s.Description
            })
            .ToListAsync();

        return ApiResponse.Success(list);
    }

    public async Task<ApiResponse> GetSchedules(long? staffId, DateTime? date)
    {
        var q = _db.StaffSchedules
            .AsNoTracking()
            .Where(s => s.TenantId == TenantId && s.Status == 1);

        if (staffId.HasValue)
            q = q.Where(s => s.StaffId == staffId.Value);

        if (date.HasValue)
        {
            var dayOfWeek = (int)date.Value.DayOfWeek;
            var dateOnly = date.Value.Date;
            q = q.Where(s => (s.DateType == 0 && s.DayOfWeek == dayOfWeek)
                          || (s.DateType == 1 && s.SpecificDate != null && s.SpecificDate.Value.Date == dateOnly));
        }

        var list = await q
            .OrderBy(s => s.Id)
            .Select(s => new
            {
                s.Id,
                s.StaffId,
                StaffName = _db.Staff.Where(st => st.Id == s.StaffId).Select(st => st.Name).FirstOrDefault(),
                s.StoreId,
                s.DateType,
                s.DayOfWeek,
                s.SpecificDate,
                s.StartTime,
                s.EndTime
            })
            .ToListAsync();

        return ApiResponse.Success(list);
    }
}
