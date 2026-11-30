using CodingTracker.Models;
using CodingTracker.Services;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CodingTracker.Controllers;

public class CodingSessionController
{
    private readonly string _connectionString = ConfigurationService.ConnectionString;
    
    public void Create(CodingSession codingSession)
    {
        var insertSql = """
                        INSERT INTO codingSessions (startTime, endTime, duration)
                        VALUES (@StartTime, @EndTime, @Duration);
                        """;
        using var connection = new SqliteConnection(_connectionString);
        
        connection.Execute(insertSql, codingSession);
    }

    public void Update(CodingSession codingSession)
    {
        var updateSql = """
                        UPDATE codingSessions
                        SET startTime = @StartTime, endTime = @EndTime, duration = @Duration
                        WHERE id = @Id;
                        """;
        using var connection = new SqliteConnection(_connectionString);
        
        connection.Execute(updateSql, codingSession);
    }

    public void Delete(int id)
    {
        var deleteSql = """
                        DELETE FROM codingSessions
                        WHERE id = @id;
                        """;
        using var connection = new SqliteConnection(_connectionString);
        connection.Execute(deleteSql, new { id });
    }

    public List<CodingSession> Read()
    {
        var selectSql = """
                        SELECT * from codingSessions;
                        """;

        using var connection = new SqliteConnection(_connectionString);
        var result = connection.Query<CodingSession>(selectSql).ToList();
        return result;
    }
}