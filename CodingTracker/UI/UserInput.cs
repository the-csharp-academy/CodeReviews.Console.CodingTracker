using CodingTracker.Controllers;
using CodingTracker.Models;
using Spectre.Console;

namespace CodingTracker.UI;

public static class UserInput
{
    private static readonly CodingSessionController s_codingSessionController = new CodingSessionController();
    public static void Create()
    {
        var codingSession = new CodingSession
        {
            StartTime = AnsiConsole.Ask<DateTime>(
                "Enter the start time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]"),
            EndTime = AnsiConsole.Ask<DateTime>(
                "Enter the end time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]")
        };
        
        codingSession.Duration = codingSession.EndTime - codingSession.StartTime;
        s_codingSessionController.Create(codingSession);
    }

    public static void Update()
    {
        var codingSession = new CodingSession
        {
            Id = AnsiConsole.Ask<int>("Enter the [yellow]id[/] of the coding session"),
            StartTime = AnsiConsole.Ask<DateTime>(
                "Enter the start time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]"),
            EndTime = AnsiConsole.Ask<DateTime>(
                "Enter the end time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]")
        };
        codingSession.Duration = codingSession.EndTime - codingSession.StartTime;
        s_codingSessionController.Update(codingSession);
    }

    public static void Delete()
    {
        var id = AnsiConsole.Ask<int>("Enter the [yellow]id[/] of the coding session");
        
        s_codingSessionController.Delete(id);
    }

    public static void Read()
    {
        var sessions =  s_codingSessionController.Read();
        
        var table = new Table();
        
        table.AddColumn("Id");
        table.AddColumn("StartTime");
        table.AddColumn("EndTime");
        table.AddColumn("Duration");

        foreach (var session in sessions)
            table.AddRow(session.Id.ToString(), session.StartTime.ToString("MM/dd/yyyy HH:mm"), session.EndTime.ToString("MM/dd/yyyy HH:mm"), session.Duration.ToString());
        AnsiConsole.Write(table);
    }
}