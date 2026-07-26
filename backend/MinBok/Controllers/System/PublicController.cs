using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinBok.Data;
using MinBok.DTOs;

namespace MinBok.Controllers.System;

[ApiController]
[AllowAnonymous]
public class PublicController : ControllerBase
{
    private readonly AppDbContext _db;

    private static readonly Dictionary<string, string> FeatureNames = new()
    {
        ["feature:booking"] = "预约管理",
        ["feature:scheduling"] = "排班管理",
        ["feature:staff"] = "员工管理",
        ["feature:customer"] = "客户管理",
        ["feature:member"] = "会员体系",
        ["feature:card"] = "会员卡",
        ["feature:report_basic"] = "基础报表",
        ["feature:report_advanced"] = "高级报表",
        ["feature:marketing"] = "营销工具",
        ["feature:multi-store"] = "多门店",
        ["feature:online_payment"] = "在线支付",
        ["feature:client_miniapp"] = "客户小程序",
        ["feature:user_role"] = "用户角色",
        ["feature:api"] = "API接口",
        ["ai_chat_bot"] = "AI智能客服",
        ["ai_assistant"] = "AI经营助手",
        ["wechat_official_account"] = "公众号对接"
    };

    public PublicController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 获取公开套餐列表（首页展示）
    /// </summary>
    [HttpGet("api/v1/public/packages")]
    public async Task<ApiResponse> GetPackages()
    {
        var packages = await _db.Packages
            .OrderBy(p => p.Level)
            .Select(p => new
            {
                Id = p.Id,
                Level = (int)p.Level,
                Name = p.Name,
                Price = p.Price,
                MaxStaff = p.MaxStaff,
                MaxStores = p.MaxStores,
                MaxServices = p.MaxServices,
                Description = p.Description,
                Features = p.Features,
                PermissionCount = _db.PackagePermissions.Count(pp => pp.PackageId == p.Id)
            })
            .ToListAsync();

        // 补充每个套餐的简要 feature 列表
        var result = packages.Select(p => new
        {
            p.Id,
            p.Level,
            p.Name,
            p.Price,
            p.MaxStaff,
            p.MaxStores,
            p.MaxServices,
            p.Description,
            p.PermissionCount,
            FeatureList = (p.Features ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(code => FeatureNames.TryGetValue(code, out var name) ? name : code)
                .ToList()
        });

        return ApiResponse.Success(result);
    }
}