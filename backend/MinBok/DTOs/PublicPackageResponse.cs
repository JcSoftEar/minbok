namespace MinBok.DTOs;

public class PublicPackageResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Period { get; set; } = "年";
    public List<string> Features { get; set; } = new();
    public int StaffLimit { get; set; }
    public int StoreLimit { get; set; }
    public bool Recommended { get; set; }
}