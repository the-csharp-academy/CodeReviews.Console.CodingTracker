using static kollyaz.CodingTracker.Enums;
using kollyaz.CodingTracker.Controllers;
using Spectre.Console;

namespace kollyaz.CodingTracker;

internal class UserInterface
{
    private readonly CodingController _codingController;

    public UserInterface(CodingController codingController)
    {
        _codingController = codingController;
    }
    internal void Menu()
    {
        while (true)
        {
            var choice = AnsiConsole.Prompt(new SelectionPrompt<MainMenu>()
            .Title("[green]Coding Time Tracker[/]")
            .PageSize(6)
            .UseConverter(m => m switch
            {
                MainMenu.Add => "Add Coding Session",
                MainMenu.Stopwatch => "Start Stopwatch",
                MainMenu.View => "View Coding Sessions",
                MainMenu.Update => "Update Coding Session",
                MainMenu.Delete => "Delete Coding Session",
                MainMenu.Exit => "Exit",
                _ => m.ToString()
            }).AddChoices(Enum.GetValues<MainMenu>()));


            switch (choice)
            {
                case MainMenu.Add:
                    _codingController.AddCodingSession();
                    break;
                case MainMenu.Stopwatch:
                    _codingController.TrackCodingSession();
                    break;
                case MainMenu.View:
                    _codingController.ViewCodingSession();
                    break;
                case MainMenu.Update:
                    _codingController.UpdateCodingSession();
                    break;
                case MainMenu.Delete:
                    _codingController.DeleteCodingSession();
                    break;

                case MainMenu.Exit:
                    return;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}