using kollyaz.CodingTracker.Models;

namespace kollyaz.CodingTracker.Helpers;

internal static class CodingSessionFilter
{

  public static List<CodingSession> Apply(
    IEnumerable<CodingSession> sessions,
    DateTime? startDate,
    DateTime? endDate,
    bool descending)
  {

    List<CodingSession> filteredSessions = [.. sessions];

    if (startDate.HasValue)
    {
      filteredSessions.RemoveAll(session =>
          session.StartTime < startDate.Value);
    }

    if (endDate.HasValue)
    {
      filteredSessions.RemoveAll(session =>
          session.StartTime > endDate.Value);
    }

    filteredSessions.Sort((a, b) =>
        descending
            ? b.StartTime.CompareTo(a.StartTime)
            : a.StartTime.CompareTo(b.StartTime));

    return filteredSessions;
  }


}