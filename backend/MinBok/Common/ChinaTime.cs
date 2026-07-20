namespace MinBok.Common;

public static class ChinaTime
{
    private static readonly TimeZoneInfo ChinaZone =
        TimeZoneInfo.FindSystemTimeZoneById("China Standard Time");

    public static DateTime Now =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ChinaZone);
}
