using MinBok.Common;

namespace MinBok.DTOs;

public class TenantApprovalQuery : PagedRequest
{
    public sbyte? Status { get; set; }
    public string? Keyword { get; set; }
    public string? SortBy { get; set; } = "CreatedAt";
    public string? SortOrder { get; set; } = "desc";
}

public class TenantApprovalListItem
{
    public long Id { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string? StoreName { get; set; }
    public IndustryType IndustryType { get; set; }
    public DateTime RegisteredAt { get; set; }
    public sbyte Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string? ApproverName { get; set; }
    public DateTime? ApprovalTime { get; set; }
    public string? RejectReason { get; set; }
}

public class ApproveRequest
{
    /// <summary>1=通过, 2=驳回</summary>
    public byte Action { get; set; }
    public string? Reason { get; set; }
}

public class ApprovalHistoryResponse
{
    public long TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public sbyte CurrentStatus { get; set; }
    public List<ApprovalRecordItem> ApprovalRecords { get; set; } = new();
}

public class ApprovalRecordItem
{
    public long Id { get; set; }
    public byte Action { get; set; }
    public string ActionText { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ApprovalCountsResponse
{
    public int Pending { get; set; }
    public int Approved { get; set; }
    public int Rejected { get; set; }
}

public class RegisterPendingResponse
{
    public string Status { get; set; } = "pending";
    public string Message { get; set; } = string.Empty;
    public string? TenantName { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? StoreName { get; set; }
    public IndustryType IndustryType { get; set; }
}

public class UpdateConfigRequest
{
    public string ConfigKey { get; set; } = string.Empty;
    public string ConfigValue { get; set; } = string.Empty;
    public string? Description { get; set; }
}