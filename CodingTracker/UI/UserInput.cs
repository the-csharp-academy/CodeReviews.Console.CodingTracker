using CodingTracker.Controllers;
using CodingTracker.Enums;
using CodingTracker.Models;
using CodingTracker.Validation;
using Spectre.Console;

namespace CodingTracker.UI;

public static class UserInput
{
    private static readonly CodingSessionController s_codingSessionController = new();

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
            }
        } while (Continue());
    }

    private static bool Continue()
    {
        if (!AnsiConsole.Confirm("Continue?"))
        {
            Console.WriteLine("See you soon!");
            return false;
        }
        return true;
    }
    
    private static void Create()
    {
        var startDate = AnsiConsole.Prompt(new TextPrompt<DateTime>("Enter the start time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]")
            .Validate(InputValidation.ValidateDateInCurrentYear));

        var endDate =
            AnsiConsole.Prompt(new TextPrompt<DateTime>("Enter the end time of the coding session in format [yellow](yyyy-MM-dd HH:mm)[/]")
                .Validate(InputValidation.ValidateDateInCurrentYear)
                .Validate(endDate => endDate.ValidateEndDateGreaterThanStartDate(startDate)));

        var codingSession = new CodingSession
        {
            StartTime = startDate,
            EndTime = endDate,
            Duration = endDate - startDate
        };
        
        s_codingSessionController.Create(codingSession);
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

        var codingSession = new CodingSession
        {
            Id = id,
            StartTime = startTime,
            EndTime = endTime,
            Duration = endTime - startTime
        };
        
        s_codingSessionController.Update(codingSession);
    }

    private static void Delete()
    {
        var id = AnsiConsole.Prompt(new TextPrompt<int>("Enter the id of the coding session")
            .Validate(InputValidation.ValidateId));
        
        if(AnsiConsole.Confirm("Are you sure you want to delete this coding session?")) 
            s_codingSessionController.Delete(id);
    }

    private static void Read()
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