using CodingTracker.Models;

namespace CodingTracker.Controllers;

public class CodingSessionController : BaseController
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

    public List<CodingSession> Read()
    {
        var selectSql = """
                        SELECT * from codingSessions;
                        """;

        return ExecuteQuery<CodingSession>(selectSql).ToList();
    }
}