using kollyaz.CodingTracker.Controllers;
using kollyaz.CodingTracker.Models;
using kollyaz.CodingTracker.Repositories;
using Microsoft.Data.Sqlite;

namespace CodingTracker.Tests;

public class CodingRepositoryTests : IDisposable
{
  private readonly string _databasePath;
  private readonly CodingRepository _repository;

  public CodingRepositoryTests()
  {
    _databasePath = Path.Combine(
        Path.GetTempPath(),
        $"{Guid.NewGuid()}.db"
    );

    string connectionString = $"Data Source={_databasePath};Pooling=False";

    var databaseController = new DatabaseController(connectionString);

    databaseController.InitializeDatabase();

    _repository = new CodingRepository(databaseController);
  }

  public void Dispose()
  {
    SqliteConnection.ClearAllPools();

    if (File.Exists(_databasePath))
    {
      File.Delete(_databasePath);
    }
  }
  [Fact]
  public void AddSession_ShouldSaveSessionToDatabase()
  {
    var session = new CodingSession(
        new DateTime(2026, 12, 2, 9, 0, 0),
        new DateTime(2026, 12, 2, 11, 0, 0)
    );

    try
    {
      _repository.AddSession(session);

      var sessions = _repository.GetAllSessions();

      var savedSession = Assert.Single(sessions);

      Assert.Equal(session.StartTime, savedSession.StartTime);
      Assert.Equal(session.EndTime, savedSession.EndTime);
    }
    finally
    {
      Dispose();
    }
  }

  [Fact]
  public void UpdateSession_ShouldUpdateExistingSession()
  {
    var session = new CodingSession(
        new DateTime(2026, 12, 2, 9, 0, 0),
        new DateTime(2026, 12, 2, 11, 0, 0)
    );

    try
    {
      _repository.AddSession(session);

      var savedSession = Assert.Single(_repository.GetAllSessions());

      savedSession.Update(
          new DateTime(2026, 12, 2, 13, 0, 0),
          new DateTime(2026, 12, 2, 15, 0, 0)
      );

      _repository.UpdateSession(savedSession);

      var updatedSession = Assert.Single(_repository.GetAllSessions());

      Assert.Equal(
          new DateTime(2026, 12, 2, 13, 0, 0),
          updatedSession.StartTime
      );

      Assert.Equal(
          new DateTime(2026, 12, 2, 15, 0, 0),
          updatedSession.EndTime
      );
    }
    finally
    {
      Dispose();
    }
  }

  [Fact]
  public void UpdateSession_ShouldDeleteExistingSession()
  {
    var session = new CodingSession(
        new DateTime(2026, 12, 2, 9, 0, 0),
        new DateTime(2026, 12, 2, 11, 0, 0)
    );

    try
    {
      _repository.AddSession(session);

      var savedSession = Assert.Single(_repository.GetAllSessions());

      _repository.DeleteSession(savedSession.Id);
      var sessions = _repository.GetAllSessions();

      Assert.Empty(sessions);
    }
    finally
    {
      Dispose();
    }
  }

  [Fact]
  public void DeleteSession_ShouldThrowExeption_WhenIdDoesNotExist()
  {
    try
    {
      var exception = Assert.Throws<InvalidOperationException>(
        () => _repository.DeleteSession(999)
      );

      Assert.Equal(
            "No coding session found with ID 999.",
            exception.Message
        );
    }
    finally
    {
      Dispose();
    }

  }

  [Fact]
  public void UpdateSession_ShouldThrowExeption_WhenIdDoesNotExist()
  {
    var session = new CodingSession(
        new DateTime(2026, 12, 2, 9, 0, 0),
        new DateTime(2026, 12, 2, 11, 0, 0)
    )
    {
      Id = 999
    };

    try
    {
      var exception = Assert.Throws<InvalidOperationException>(
        () => _repository.UpdateSession(session)
      );
      Assert.Equal(
        "No coding session found with ID 999.",
        exception.Message
      );
    }
    finally
    {
      Dispose();
    }
  }

  [Fact]
  public void GetAllSessions_ShouldReturnEmptyList_WhenNoSessionsExist()
  {
    try
    {
      var session = _repository.GetAllSessions();
      Assert.Empty(session);
    }
    finally
    {
      Dispose();
    }
  }

  [Fact]
  public void GetAllSessions_ShouldReturnAllSessions()
  {
    var session1 = new CodingSession(
        new DateTime(2026, 12, 2, 9, 0, 0),
        new DateTime(2026, 12, 2, 11, 0, 0)
    );

    var session2 = new CodingSession(
        new DateTime(2026, 12, 3, 13, 0, 0),
        new DateTime(2026, 12, 3, 15, 0, 0)
    );

    var session3 = new CodingSession(
        new DateTime(2026, 12, 4, 10, 0, 0),
        new DateTime(2026, 12, 4, 12, 0, 0)
    );

    _repository.AddSession(session1);
    _repository.AddSession(session2);
    _repository.AddSession(session3);

    var sessions = _repository.GetAllSessions();

    Assert.Equal(3, sessions.Count());
  }
}