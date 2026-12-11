using Xunit;
using kollyaz.CodingTracker.Models;
using kollyaz.CodingTracker.Helpers;

namespace CodingTracker.Tests;

public class CodingSessionFilterTests
{
  [Fact]
  public void Apply_ShouldIncludeSessionAtStartDate()
  {
    var startDate = new DateTime(2026, 12, 7, 0, 0, 0);
    var endDate = new DateTime(2026, 12, 7, 23, 59, 59);

    var session = new CodingSession(
        startDate,
        startDate.AddHours(1)
    );

    var sessions = new List<CodingSession> { session };

    var result = CodingSessionFilter.Apply(
        sessions,
        startDate,
        endDate,
        descending: false
    );

    Assert.Single(result);
    Assert.Equal(startDate, result[0].StartTime);
  }

  [Fact]
  public void Apply_ShouldSortSessionsDescending()
  {
    var olderSession = new CodingSession(
        new DateTime(2026, 12, 5, 10, 0, 0),
        new DateTime(2026, 12, 5, 11, 0, 0)
    );

    var newerSession = new CodingSession(
        new DateTime(2026, 12, 7, 10, 0, 0),
        new DateTime(2026, 12, 7, 11, 0, 0)
    );

    var sessions = new List<CodingSession>
    {
        olderSession,
        newerSession
    };

    var result = CodingSessionFilter.Apply(
        sessions,
        startDate: null,
        endDate: null,
        descending: true
    );

    Assert.Equal(newerSession.StartTime, result[0].StartTime);
    Assert.Equal(olderSession.StartTime, result[1].StartTime);
  }

  [Fact]
  public void Apply_ShouldSortSessionsAscending()
  {
    var olderSession = new CodingSession(
        new DateTime(2026, 12, 5, 10, 0, 0),
        new DateTime(2026, 12, 5, 11, 0, 0)
    );

    var newerSession = new CodingSession(
        new DateTime(2026, 12, 7, 10, 0, 0),
        new DateTime(2026, 12, 7, 11, 0, 0)
    );

    var sessions = new List<CodingSession>
    {
      newerSession,
      olderSession
    };

    var result = CodingSessionFilter.Apply(
      sessions,
      startDate: null,
      endDate: null,
      descending: false
    );

    Assert.Equal(result[0].StartTime, olderSession.StartTime);
    Assert.Equal(result[1].StartTime, newerSession.StartTime);

  }

  [Fact]
  public void Apply_ShouldNotModifyOriginalList()
  {
    var olderSession = new CodingSession(
        new DateTime(2026, 12, 5, 10, 0, 0),
        new DateTime(2026, 12, 5, 11, 0, 0)
    );

    var newerSession = new CodingSession(
        new DateTime(2026, 12, 7, 10, 0, 0),
        new DateTime(2026, 12, 7, 11, 0, 0)
    );

    var sessions = new List<CodingSession>
    {
      olderSession,
      newerSession
    };

    var result = CodingSessionFilter.Apply(
      sessions,
      new DateTime(2026, 12, 7),
      null,
      false
    );

    Assert.Equal(2, sessions.Count);
  }
}