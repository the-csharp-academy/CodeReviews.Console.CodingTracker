using kollyaz.CodingTracker.Helpers;
using kollyaz.CodingTracker.Interfaces;
using kollyaz.CodingTracker.Models;

namespace kollyaz.CodingTracker.Testing;

internal class FakeCodingRepository : ICodingRepository
{
  private int _nextId = 1;
  private readonly List<CodingSession> _sessions = [];

  public IReadOnlyList<CodingSession> GetAllSessions()
  {
    return [.. _sessions];
  }

  public IReadOnlyList<CodingSession> GetSessions(
     DateTime? startDate,
     DateTime? endDate,
     bool descending)
  {
    var sessions = GetAllSessions();

    return CodingSessionFilter.Apply(
      sessions,
      startDate,
      endDate,
      descending
    );
  }

  public void AddSession(CodingSession session)
  {
    session.Id = _nextId;
    _nextId++;

    _sessions.Add(session);
  }

  public void UpdateSession(CodingSession session)
  {
    var existingSession = _sessions.FirstOrDefault(s => s.Id == session.Id) ?? throw new InvalidOperationException(
        $"No coding session found with ID {session.Id}."
      );

    existingSession.Update(session.StartTime, session.EndTime);
  }

  public void DeleteSession(int id)
  {
    var sessionToDelete = _sessions.FirstOrDefault(s => s.Id == id) ??
      throw new InvalidOperationException(
        $"No coding session found with ID {id}."
      );

    _sessions.Remove(sessionToDelete);
  }
}