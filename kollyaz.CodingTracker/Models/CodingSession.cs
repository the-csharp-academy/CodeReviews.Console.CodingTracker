namespace kollyaz.CodingTracker.Models;

class CodingSession
{
    public int Id { get; internal set; }
    public DateTime StartTime { get; private set; }
    public DateTime EndTime { get; private set; }
    public TimeSpan Duration => EndTime - StartTime;

    public CodingSession()
    {
    }

    public CodingSession(DateTime startTime, DateTime endTime)
    {
        if (endTime <= startTime)
        {
            throw new ArgumentException("End time must be after start time");
        }

        StartTime = startTime;
        EndTime = endTime;
    }

    public void Update(DateTime startTime, DateTime endTime)
    {
        if (endTime <= startTime)
        {
            throw new ArgumentException("End time must be after start time.");
        }

        StartTime = startTime;
        EndTime = endTime;
    }
}

