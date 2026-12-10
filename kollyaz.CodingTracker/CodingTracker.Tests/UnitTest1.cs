using kollyaz.CodingTracker.Models;
using kollyaz.CodingTracker.Helpers;
using kollyaz.CodingTracker.Testing;


namespace CodingTracker.Tests;

public class UnitTest1
{
    [Fact]
    public void DeleteSession_ShouldThrowException_WhenIdDoesNotExist()
    {
        var repository = new FakeCodingRepository();

        Assert.Throws<InvalidOperationException>(
          () => repository.DeleteSession(99)
        );
    }

    [Fact]
    public void UpdateSession_ShouldThrowException_WhenIdDoesNotExist()
    {
        var repository = new FakeCodingRepository();

        var session = new CodingSession(
            new DateTime(2026, 12, 2, 9, 0, 0),
            new DateTime(2026, 12, 2, 11, 0, 0)
        )
        {
            Id = 99
        };

        Assert.Throws<InvalidOperationException>(
          () => repository.UpdateSession(session)
        );
    }

    [Fact]
    public void GetSessions_ShouldReturnOnlySessionsAfterStartDate()
    {
        var repository = new FakeCodingRepository();

        var oldSession = new CodingSession(
            new DateTime(2026, 11, 30, 10, 0, 0),
            new DateTime(2026, 11, 30, 11, 0, 0)
        );

        var newSession = new CodingSession(
            new DateTime(2026, 12, 2, 10, 0, 0),
            new DateTime(2026, 12, 2, 11, 0, 0)
        );

        repository.AddSession(oldSession);
        repository.AddSession(newSession);

        DateTime startDate = new(2026, 12, 1);

        var result = repository.GetSessions(startDate, null, false);

        Assert.Single(result);
        Assert.Equal(newSession.Id, result.ElementAt(0).Id);
    }

    [Fact]
    public void GetSessions_ShouldSortNewestFirstWhenDescending()
    {
        var repository = new FakeCodingRepository();

        var olderSession = new CodingSession(
            new DateTime(2026, 12, 1, 10, 0, 0),
            new DateTime(2026, 12, 1, 11, 0, 0)
        );

        var newerSession = new CodingSession(
            new DateTime(2026, 12, 5, 10, 0, 0),
            new DateTime(2026, 12, 5, 11, 0, 0)
        );

        repository.AddSession(olderSession);
        repository.AddSession(newerSession);

        var result = repository.GetSessions(null, null, true);

        Assert.Equal(newerSession.Id, result.ElementAt(0).Id);
        Assert.Equal(olderSession.Id, result.ElementAt(1).Id);
    }
    [Fact]
    public void GetSessions_ShouldSortNewestFirstWhenAscending()
    {
        var repository = new FakeCodingRepository();

        var olderSession = new CodingSession(
            new DateTime(2026, 12, 1, 10, 0, 0),
            new DateTime(2026, 12, 1, 11, 0, 0)
        );

        var newerSession = new CodingSession(
            new DateTime(2026, 12, 5, 10, 0, 0),
            new DateTime(2026, 12, 5, 11, 0, 0)
        );

        repository.AddSession(olderSession);
        repository.AddSession(newerSession);

        var result = repository.GetSessions(null, null, false);

        Assert.Equal(olderSession.Id, result.ElementAt(0).Id);
        Assert.Equal(newerSession.Id, result.ElementAt(1).Id);
    }

    [Fact]
    public void GetSessions_ShouldIncludeSessionAtStartDate()
    {
        var repository = new FakeCodingRepository();

        var startDate = new DateTime(2026, 12, 7, 0, 0, 0);
        var endDate = new DateTime(2026, 12, 7, 23, 59, 59);

        var session = new CodingSession(
            startDate,
            startDate.AddHours(1)
        );
        repository.AddSession(session);

        var result = repository.GetSessions(
            startDate,
            endDate,
            descending: false
        );

        Assert.Single(result);
        Assert.Equal(startDate, result.ElementAt(0).StartTime);
    }

    [Fact]
    public void GetSessions_ShouldIncludeSessionAtEndDate()
    {
        var repository = new FakeCodingRepository();

        var startDate = new DateTime(2026, 12, 7, 0, 0, 0);
        var endDate = new DateTime(2026, 12, 7, 23, 59, 59);

        var session = new CodingSession(
            endDate,
            endDate.AddMinutes(30)
        );

        repository.AddSession(session);

        var result = repository.GetSessions(
            startDate,
            endDate,
            descending: false
        );

        Assert.Single(result);
        Assert.Equal(endDate, result.ElementAt(0).StartTime);
    }

    [Fact]
    public void GetSessions_ShouldExcludeSessionAfterEndDate()
    {
        var repository = new FakeCodingRepository();

        var startDate = new DateTime(2026, 12, 7, 0, 0, 0);
        var endDate = new DateTime(2026, 12, 7, 23, 59, 59);

        var session = new CodingSession(
            endDate.AddSeconds(1),
            endDate.AddMinutes(30)
        );

        repository.AddSession(session);

        var result = repository.GetSessions(
            startDate,
            endDate,
            descending: false
        );

        Assert.Empty(result);
    }

    [Fact]
    public void GetSessions_ShouldExcludeSessionBeforeStartDate()
    {
        var repository = new FakeCodingRepository();

        var startDate = new DateTime(2026, 12, 7, 0, 0, 0);
        var endDate = new DateTime(2026, 12, 7, 23, 59, 59);

        var session = new CodingSession(
            startDate.AddSeconds(-1),
            startDate.AddMinutes(30)
        );

        repository.AddSession(session);

        var result = repository.GetSessions(
            startDate,
            endDate,
            descending: false
        );

        Assert.Empty(result);
    }
}