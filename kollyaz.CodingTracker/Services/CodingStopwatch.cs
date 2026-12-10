using System.Diagnostics;

namespace kollyaz.CodingTracker.Services;

internal class CodingStopwatch
{
    private readonly Stopwatch _stopwatch = new();

    public void Start()
    {
        _stopwatch.Start();
    }

    public void Stop()
    {
        _stopwatch.Stop();
    }
    public void Reset()
    {
        _stopwatch.Reset();
    }

    public TimeSpan Elapsed => _stopwatch.Elapsed;

    public string FormattedElapsed =>
        $"{(int)Elapsed.TotalHours:00}:{Elapsed.Minutes:00}:{Elapsed.Seconds:00}";
}