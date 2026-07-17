namespace MinBok.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
public class PackagePermissionAttribute : Attribute
{
    public Common.PackageLevel MinimumLevel { get; }

    public PackagePermissionAttribute(Common.PackageLevel minimumLevel)
    {
        MinimumLevel = minimumLevel;
    }
}
