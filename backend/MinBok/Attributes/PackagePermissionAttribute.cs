namespace MinBok.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
public class PackagePermissionAttribute : Attribute
{
    public string Code { get; }

    public PackagePermissionAttribute(string code)
    {
        Code = code;
    }
}
