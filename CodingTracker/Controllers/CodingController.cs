using CodingTracker.Exceptions;
using CodingTracker.Models;

namespace CodingTracker.Controllers;

public class CodingController : BaseController
{
    public void Create(CodingSession codingSession)
    {
        var insertSql = """
                        INSERT INTO codingSessions (startTime, endTime, duration)
                        VALUES (@StartTime, @EndTime, @Duration);
                        """;
        ExecuteCommand(codingSession, insertSql);
    }

    public void Update(CodingSession codingSession)
    {
        var updateSql = """
                        UPDATE codingSessions
                        SET startTime = @StartTime, endTime = @EndTime, duration = @Duration
                        WHERE id = @Id;
                        """;
        ExecuteCommand(codingSession, updateSql);
    }

    public void Delete(int id)
    {
        var deleteSql = """
                        DELETE FROM codingSessions
                        WHERE id = @id;
                        """;
        ExecuteCommand(new { id }, deleteSql);
    }

    public List<CodingSession> Read(string? filter = null, object? parameters = null)
    {
        var selectSql = """
                        SELECT * from codingSessions
                        """;
        if (filter != null)
            selectSql += $"\n{filter}";

        return ExecuteQuery<CodingSession>(selectSql, parameters).ToList();
    }

    public CodingSession Read(int id)
    {
        var selectSql = """
                        SELECT * from codingSessions
                        WHERE id = @id;
                        """;
        
        var session = ExecuteQuerySingle<CodingSession>(selectSql, new { id });
        if (session is null)
            throw new NotFoundException(nameof(CodingSession), id);
        return session;
    }
}