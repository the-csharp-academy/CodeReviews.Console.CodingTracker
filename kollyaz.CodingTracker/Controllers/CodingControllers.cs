using Spectre.Console;
using kollyaz.CodingTracker.Models;
using kollyaz.CodingTracker.Helpers;
using kollyaz.CodingTracker.Interfaces;
using kollyaz.CodingTracker.Services;
using kollyaz.CodingTracker.Enums;

namespace kollyaz.CodingTracker.Controllers;

internal class CodingController
{
  private readonly ICodingRepository _codingRepository;

  public CodingController(ICodingRepository codingRepository)
  {
    _codingRepository = codingRepository;
  }

  public void AddCodingSession()
  {
    AnsiConsole.MarkupLine("[green]Adding a coding session...[/]");

    DateTime startTime = DateTimeHelper.GetDateTime("Enter start time");

    DateTime endTime = DateTimeHelper.GetEndTimeAfter(startTime);

    var session = new CodingSession(startTime, endTime);

    _codingRepository.AddSession(session);

    AnsiConsole.MarkupLine("[green]Coding session recorded![/]");

    AnsiConsole.MarkupLine($"Duration: [yellow] {(int)session.Duration.TotalHours} hours and {session.Duration.Minutes} minutes[/]\n");
  }

  public void ViewCodingSession()
  {
    var filter = AnsiConsole.Prompt(
      new SelectionPrompt<SessionFilter>()
      .Title("How would you like to filter your sessions?")
      .AddChoices(Enum.GetValues<SessionFilter>())
    );

    DateTime? startDate = null;
    DateTime? endDate = null;

    switch (filter)
    {
      case SessionFilter.All:
        break;

      case SessionFilter.Day:
        DateTime selectedDate = DateTimeHelper.GetDate("Enter date");
        startDate = selectedDate.Date;
        endDate = selectedDate.Date.AddDays(1).AddTicks(-1);
        break;

      case SessionFilter.Week:
        DateTime weekDate = DateTimeHelper.GetDate("Enter week");

        int daysFromMonday = ((int)weekDate.DayOfWeek + 6) % 7;

        startDate = weekDate.Date.AddDays(-daysFromMonday);
        endDate = startDate.Value.AddDays(7).AddTicks(-1);
        break;

      case SessionFilter.Year:
        int year = AnsiConsole.Ask<int>("Enter year:");

        startDate = new DateTime(year, 1, 1);
        endDate = new DateTime(year, 12, 31, 23, 59, 59).AddTicks(9999999);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }

    var sortOrder = AnsiConsole.Prompt(
      new SelectionPrompt<SessionSort>()
        .Title("How would you like to sort your sessions?")
        .AddChoices(Enum.GetValues<SessionSort>())
    );

    AnsiConsole.WriteLine($"[Start: {startDate}] - [End: {endDate}]");

    var sessions = _codingRepository.GetSessions(
      startDate,
      endDate,
      descending: sortOrder == SessionSort.NewestFirst
    );

    if (!sessions.Any())
    {
      AnsiConsole.MarkupLine("There are no records yet.");
      return;
    }

    var table = new Table();

    table.AddColumn("ID");
    table.AddColumn("Start Time");
    table.AddColumn("End Time");
    table.AddColumn("Duration");

    foreach (var session in sessions)
    {
      table.AddRow(
          session.Id.ToString(),
          DateTimeHelper.FormatForDatabase(session.StartTime),
          DateTimeHelper.FormatForDatabase(session.EndTime),
          $"{(int)session.Duration.TotalHours}h {session.Duration.Minutes}m {session.Duration.Seconds}s"
      );
    }
    AnsiConsole.Write(table);
  }

  public void UpdateCodingSession()
  {
    var sessions = _codingRepository.GetAllSessions();

    if (!sessions.Any())
    {
      AnsiConsole.MarkupLine("[red]No coding sessions found![/]");
      return;
    }

    var sessionToUpdate = AnsiConsole.Prompt(
        new SelectionPrompt<CodingSession>()
        .Title("Select a session to update:")
        .UseConverter(s => $"ID: {s.Id} | {s.StartTime:dd/MM/yyyy HH:mm}")
        .AddChoices(sessions)
    );

    DateTime newStartTime = DateTimeHelper.GetDateTime("Enter new start time");

    DateTime newEndTime = DateTimeHelper.GetEndTimeAfter(newStartTime, "Enter new end time");

    sessionToUpdate.StartTime = newStartTime;
    sessionToUpdate.EndTime = newEndTime;

    _codingRepository.UpdateSession(sessionToUpdate);

    AnsiConsole.MarkupLine("[green]Coding session updated successfully![/]");
  }

  public void DeleteCodingSession()
  {
    var sessions = _codingRepository.GetAllSessions();

    if (!sessions.Any())
    {
      AnsiConsole.MarkupLine("[red]No coding sessions found![/]");
      return;
    }

    var sessionToDelete = AnsiConsole.Prompt(
        new SelectionPrompt<CodingSession>()
        .Title("Select session you wish to delete")
        .UseConverter((s => $"ID: {s.Id} | {s.StartTime:dd/MM/yyyy HH:mm}"))
        .AddChoices(sessions)
    );

    if (AnsiConsole.Confirm("Are you sure you want to delete this session?"))
    {
      _codingRepository.DeleteSession(sessionToDelete.Id);

      AnsiConsole.MarkupLine("[green]Coding session deleted successfully![/]");
    }
    else
    {
      AnsiConsole.MarkupLine("[yellow]Deletion cancelled![/]");
    }
  }
  public void TrackCodingSession()
  {
    var codingStopwatch = new CodingStopwatch();

    AnsiConsole.MarkupLine("[green]Coding session started![/]");
    AnsiConsole.MarkupLine("[yellow]Press any key to stop.[/]");

    DateTime startTime = DateTime.Now;

    codingStopwatch.Start();

    AnsiConsole.Live(new Markup("[green]00:00:00[/]"))
      .Start(ctx =>
      {
        while (!Console.KeyAvailable)
        {
          ctx.UpdateTarget(
            new Markup($"[green]{codingStopwatch.FormattedElapsed}[/]")
          );

          Thread.Sleep(250);
        }

        Console.ReadKey(true);
        codingStopwatch.Stop();

        ctx.UpdateTarget(
          new Markup($"[yellow]{codingStopwatch.FormattedElapsed}[/]")

        );
      });

    DateTime endTime = startTime.Add(codingStopwatch.Elapsed);

    var session = new CodingSession(startTime, endTime);

    if (AnsiConsole.Confirm("Save this coding session?"))
    {
      _codingRepository.AddSession(session);

      AnsiConsole.MarkupLine("[green]Coding session saved![/]");
    }
    else
    {
      AnsiConsole.MarkupLine("[yellow]Coding session discarded.[/]");
    }
  }
}