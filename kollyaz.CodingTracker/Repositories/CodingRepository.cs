using System.Globalization;
using Dapper;
using kollyaz.CodingTracker.Models;
using kollyaz.CodingTracker.Controllers;
using kollyaz.CodingTracker.Helpers;
using kollyaz.CodingTracker.Interfaces;

namespace kollyaz.CodingTracker.Repositories;

internal class CodingRepository : ICodingRepository
{
    private readonly DatabaseController _databaseController;

    public CodingRepository(DatabaseController databaseController)
    {
        _databaseController = databaseController;
    }

    public IReadOnlyList<CodingSession> GetAllSessions()
    {
        using var connection = _databaseController.GetConnection();

        string sql = "SELECT * FROM CodingSessions;";

        return connection.Query(sql)
            .Select(row => new CodingSession(
                DateTimeHelper.ParseFromDatabase((string)row.StartTime),
                DateTimeHelper.ParseFromDatabase((string)row.EndTime))
            {
                Id = Convert.ToInt32(row.Id, CultureInfo.InvariantCulture)
            })
            .ToList();
    }

    public void AddSession(CodingSession session)
    {
        using var connection = _databaseController.GetConnection();

        string sql = """
                               INSERT INTO CodingSessions (StartTime, EndTime)
                               VALUES (@StartTime, @EndTime);
                               SELECT last_insert_rowid();
                           """;

        session.Id = Convert.ToInt32(connection.ExecuteScalar<long>(sql, new
        {
            StartTime = DateTimeHelper.FormatForDatabase(session.StartTime),
            EndTime = DateTimeHelper.FormatForDatabase(session.EndTime)
        }), CultureInfo.InvariantCulture);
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

    public void UpdateSession(CodingSession session)
    {
        if (session.EndTime <= session.StartTime)
        {
            throw new ArgumentException("End time must be after start time.");
        }

        using var connection = _databaseController.GetConnection();

        string sql = """
                               UPDATE CodingSessions
                               SET StartTime = @StartTime,
                                   EndTime = @EndTime
                               WHERE Id = @Id;
                           """;

        var rowsAffected = connection.Execute(sql, new
        {
            StartTime = DateTimeHelper.FormatForDatabase(session.StartTime),
            EndTime = DateTimeHelper.FormatForDatabase(session.EndTime),
            session.Id
        });

        if (rowsAffected == 0)
        {
            throw new InvalidOperationException(
                $"No coding session found with ID {session.Id}."
                );
        }
    }

    public void DeleteSession(int id)
    {
        using var connection = _databaseController.GetConnection();

        string sql = """
                               DELETE FROM CodingSessions
                               WHERE Id = @Id
                           """;

        var rowsAffected = connection.Execute(sql, new
        {
            Id = id
        });

        if (rowsAffected == 0)
        {
            throw new InvalidOperationException($"No coding session found with ID {id}.");
        }
    }

}