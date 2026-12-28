namespace CodingTracker;

public static class Helper
{
    public static bool IsValidDate(string date)
    {
        return DateTime.TryParseExact(date, "dd-MM-yy", null, System.Globalization.DateTimeStyles.None, out _);
    }

    public static bool IsValidDuration(string duration)
    {
        return TimeSpan.TryParseExact(duration, "hh\\:mm", null, out _);
    }
}