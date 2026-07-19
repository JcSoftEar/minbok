namespace MinBok.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class TenantPermissionAttribute : Attribute
{
    public string Code { get; }

    public TenantPermissionAttribute(string code)
    {
        Code = code;
    }
}
