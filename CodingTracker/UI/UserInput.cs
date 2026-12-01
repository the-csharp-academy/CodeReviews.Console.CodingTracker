using CodingTracker.Constants;
using CodingTracker.Controllers;
using CodingTracker.Enums;
using CodingTracker.Models;
using CodingTracker.Services;
using CodingTracker.Validation;
using Spectre.Console;

namespace CodingTracker.UI;

public static class UserInput
{
    private static readonly CodingController SCodingController = new();

    public static void MainMenu()
    {
        do
        {
            Console.Clear();

            var userChoice = AnsiConsole.Prompt(
                new SelectionPrompt<MenuOptions>()
                    .Title("What would you like to do?")
                    .AddChoices(Enum.GetValues<MenuOptions>()));
            
            switch (userChoice)
            {
                case MenuOptions.Create:
                    Create();
                    break;
                case MenuOptions.Update:
                    Update();
                    break;
                case MenuOptions.Delete:
                    Delete();
                    break;
                case MenuOptions.Read:
                    Read();
                    break;
                case MenuOptions.StartSession:
                    StartSession();
                    break;
            }
        } while (Continue());
    }

    private static bool Continue()
    {
        if (AnsiConsole.Confirm("Continue?")) return true;
        
        Console.WriteLine("See you soon!");
        return false;
    }

    private static void StartSession()
    {
        var codingSession = CodingService.LogSession();

        SCodingController.Create(codingSession);
    }

    private static void Create()
    {
        var startTime = AnsiConsole.Prompt(new TextPrompt<DateTime>("Enter the start time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]")
            .Validate(InputValidation.ValidateDateInCurrentYear));

        var endTime =
            AnsiConsole.Prompt(new TextPrompt<DateTime>("Enter the end time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]")
                .Validate(InputValidation.ValidateDateInCurrentYear)
                .Validate(endDate => endDate.ValidateEndDateGreaterThanStartDate(startTime)));
        
        SCodingController.Create(CreateSession(startTime, endTime));
    }

    private static void Update()
    {
        var id = AnsiConsole.Prompt(new TextPrompt<int>("Enter the id of the coding session")
            .Validate(InputValidation.ValidateId));
        
        var startTime = AnsiConsole.Prompt(new TextPrompt<DateTime>("Enter the start time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]")
            .Validate(InputValidation.ValidateDateInCurrentYear));

        var endTime =
            AnsiConsole.Prompt(new TextPrompt<DateTime>("Enter the end time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]")
                .Validate(InputValidation.ValidateDateInCurrentYear)
                .Validate(endDate => endDate.ValidateEndDateGreaterThanStartDate(startTime)));
        
        SCodingController.Update(CreateSession(startTime, endTime, id));
    }

    private static void Delete()
    {
        var id = AnsiConsole.Prompt(new TextPrompt<int>("Enter the id of the coding session")
            .Validate(InputValidation.ValidateId));
        
        if(AnsiConsole.Confirm("Are you sure you want to delete this coding session?")) 
            SCodingController.Delete(id);
    }

    private static void Read()
    {
        Console.Clear();
        
        var filter = AnsiConsole.Prompt(
            new SelectionPrompt<Filter>()
                .Title("Choose filter to apply on read data")
                .AddChoices(Enum.GetValues<Filter>()));

        List<CodingSession> sessions;
        switch (filter)
        {
            case Filter.ByDays:
                var days = AnsiConsole.Prompt(new TextPrompt<int>("Enter the amount of days to fetch")
                    .Validate(InputValidation.ValidateDaysQuery));
                sessions = SCodingController.Read(FilterConstants.LastNDays, new { n = days});
                break;
            case Filter.ByWeeks:
                var weeks = AnsiConsole.Prompt(new TextPrompt<int>("Enter the amount of weeks to fetch")
                    .Validate(InputValidation.ValidateWeeksQuery));
                sessions = SCodingController.Read(FilterConstants.LastNWeeks, new { n = weeks});
                break;
            case Filter.NoFilter:
            default:
                sessions = SCodingController.Read();
                break;
        }
        
        ShowTable(sessions);
    }

    private static void ShowTable(List<CodingSession> sessions)
    {
        var table = new Table();
        
        table.AddColumn("Id");
        table.AddColumn("StartTime");
        table.AddColumn("EndTime");
        table.AddColumn("Duration");

        foreach (var session in sessions)
            table.AddRow(session.Id.ToString(), session.StartTime.ToString("MM/dd/yyyy HH:mm"), session.EndTime.ToString("MM/dd/yyyy HH:mm"), session.Duration.ToString());
        AnsiConsole.Write(table);
    }

    private static CodingSession CreateSession(DateTime startTime, DateTime endTime, int id = 0)
    {
        var session = new CodingSession
        {
            StartTime = startTime,
            EndTime = endTime,
            Duration = endTime - startTime
        };

        if (id is not 0)
            session.Id = id;
        
        return session;
    }
}