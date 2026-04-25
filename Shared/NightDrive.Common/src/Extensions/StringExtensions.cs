namespace NightDrive.Common.Extensions;

public static class StringExtensions
{
    public static string OrNotAvailable(this string ?s)
    {
        return s ?? "N/A";
    }
}