using MinBok.Common;

namespace MinBok.Tests;

public class TenantContextTests
{
    [Fact]
    public void DefaultState_HasNoTenant()
    {
        var context = new TenantContext();
        Assert.Null(context.TenantId);
        Assert.False(context.HasTenant);
    }

    [Fact]
    public void SetTenantId_ReflectsInHasTenant()
    {
        var context = new TenantContext { TenantId = 42 };
        Assert.Equal(42, context.TenantId);
        Assert.True(context.HasTenant);
    }

    [Fact]
    public void SetTenantIdToNull_ResetsHasTenant()
    {
        var context = new TenantContext { TenantId = 42 };
        Assert.True(context.HasTenant);

        context.TenantId = null;
        Assert.Null(context.TenantId);
        Assert.False(context.HasTenant);
    }

    [Fact]
    public void GetRequiredTenantId_Throws_WhenNotSet()
    {
        var context = new TenantContext();
        var ex = Assert.Throws<InvalidOperationException>(() => context.GetRequiredTenantId());
        Assert.Contains("TenantId is not set", ex.Message);
    }

    [Fact]
    public void GetRequiredTenantId_ReturnsValue_WhenSet()
    {
        var context = new TenantContext { TenantId = 99 };
        Assert.Equal(99, context.GetRequiredTenantId());
    }

    [Fact]
    public void TenantId_CanBeSetMultipleTimes()
    {
        var context = new TenantContext();

        context.TenantId = 1;
        Assert.Equal(1, context.TenantId);

        context.TenantId = 2;
        Assert.Equal(2, context.TenantId);

        context.TenantId = 3;
        Assert.Equal(3, context.TenantId);
    }
}
