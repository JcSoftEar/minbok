namespace MinBok.Common;

public interface IMultiTenantEntity
{
    long TenantId { get; set; }
}
