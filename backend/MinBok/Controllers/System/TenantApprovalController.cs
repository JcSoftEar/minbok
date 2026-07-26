using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinBok.Attributes;
using MinBok.DTOs;
using MinBok.Services.System;

namespace MinBok.Controllers.System;

[ApiController]
[Route("api/v1/admin/tenant-approvals")]
[Authorize]
[SystemAdminOnly]
public class TenantApprovalController : ControllerBase
{
    private readonly TenantApprovalService _approvalService;

    public TenantApprovalController(TenantApprovalService approvalService)
    {
        _approvalService = approvalService;
    }

    [HttpGet]
    [Permission("system:tenant-approval:query")]
    public async Task<ApiResponse> GetList([FromQuery] TenantApprovalQuery query)
    {
        return await _approvalService.GetList(query);
    }

    [HttpPost("{tenantId}/approve")]
    [Permission("system:tenant-approval:approve")]
    public async Task<ApiResponse> Approve(long tenantId, [FromBody] ApproveRequest request)
    {
        var operatorId = GetUserId();
        return await _approvalService.Approve(tenantId, request, operatorId);
    }

    [HttpGet("{tenantId}/history")]
    [Permission("system:tenant-approval:query")]
    public async Task<ApiResponse> GetHistory(long tenantId)
    {
        return await _approvalService.GetHistory(tenantId);
    }

    [HttpGet("counts")]
    [Permission("system:tenant-approval:query")]
    public async Task<ApiResponse> GetCounts()
    {
        return await _approvalService.GetCounts();
    }

    private long GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return long.Parse(claim?.Value ?? "0");
    }
}