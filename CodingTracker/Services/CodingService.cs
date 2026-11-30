using System.Diagnostics;
using CodingTracker.Models;
using Spectre.Console;

namespace CodingTracker.Services;

public static class CodingService
{
    public static CodingSession LogSession()
    {
        var startTime = DateTime.Now;
        var sw = Stopwatch.StartNew();

        AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .Start("Starting session...", ctx =>
            {
                while (true)
                {
                    ctx.Status(
                        $"Elapsed: [yellow]{sw.Elapsed:hh\\:mm\\:ss}[/] [grey](Press Enter or Space to stop)[/]");

                    if (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey(intercept: true).Key;
                        if (key is ConsoleKey.Enter or ConsoleKey.Spacebar)
                        {
                            break;
                        }
                    }

                    Thread.Sleep(100);
                }
            });

        sw.Stop();

        var endTime = startTime + sw.Elapsed;

        return new CodingSession
        {
            StartTime = startTime,
            EndTime = endTime,
            Duration = sw.Elapsed
        };
    }
}