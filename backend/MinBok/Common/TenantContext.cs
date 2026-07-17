namespace MinBok.Common;

public class TenantContext
{
    private long? _tenantId;

    public long? TenantId
    {
        get => _tenantId;
        set => _tenantId = value;
    }

    public bool HasTenant => _tenantId.HasValue;

    public long GetRequiredTenantId() =>
        _tenantId ?? throw new InvalidOperationException("TenantId is not set for this request.");
}
