using System.Globalization;
using Spectre.Console;

namespace kollyaz.CodingTracker.Helpers;

internal static class DateTimeHelper
{
  public static DateTime GetDateTime(string message)
  {
    while (true)
    {
      string input = AnsiConsole.Ask<string>(
        $"[yellow]{message} (dd/MM/yyyy HH:mm): [/]");

      bool isValid = DateTime.TryParseExact(
      input,
      "dd/MM/yyyy HH:mm",
      CultureInfo.InvariantCulture,
      DateTimeStyles.None,
      out var dateTime);

      if (isValid)
      {
        return dateTime;
      }

      AnsiConsole.MarkupLine(("[red]Invalid date format. Try again.[/]"));
    }
  }

  public static DateTime GetDate(string message)
  {
    while (true)
    {
      string input = AnsiConsole.Ask<string>(
        $"[yellow]{message} (dd/MM/yyyy): [/]");

      bool isValid = DateTime.TryParseExact(
          input,
          "dd/MM/yyyy",
          CultureInfo.InvariantCulture,
          DateTimeStyles.None,
          out var date
      );

      if (isValid)
      {
        return date;
      }

      AnsiConsole.MarkupLine(
          "[red]Invalid date format. Try again.[/]");
    }
  }

  public static DateTime GetEndTimeAfter(DateTime startTime, string prompt = "Enter end time")
  {
    while (true)
    {
      DateTime endTime = GetDateTime(prompt);
      if (endTime > startTime)
      {
        return endTime;
      }

      AnsiConsole.MarkupLine("[red]End time must be after start time![/]");
    }
  }

  public static string FormatForDatabase(DateTime dateTime)
  {
    return dateTime.ToString(
        "dd/MM/yyyy HH:mm:ss",
        CultureInfo.InvariantCulture
    );
  }

  public static DateTime ParseFromDatabase(string value)
  {

    string[] formats =
    [
      "dd/MM/yyyy HH:mm",
      "dd/MM/yyyy HH:mm:ss"
    ];

    return DateTime.ParseExact(
        value,
        formats,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None
    );
  }

}