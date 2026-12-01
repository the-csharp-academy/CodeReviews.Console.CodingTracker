namespace CodingTracker.Constants;

public static class FilterConstants
{
    public const string LastNWeeks = """
                                     WHERE endTime >= datetime('now', '-' || (@n * 7) || ' days');
                                     """;
    public const string LastNDays = """
                                     WHERE endTime >= datetime('now', '-' || @n || ' days');
                                     """;
}