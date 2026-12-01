using Microsoft.Data.Sqlite;

namespace CodingTracker.Database;

public class DatabaseInitialization(string connectionString)
{
    public void CreateDatabase()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var createCodingSessionsTableSql = """
                                           CREATE TABLE IF NOT EXISTS codingSessions (
                                               id INTEGER PRIMARY KEY AUTOINCREMENT,
                                               startTime TEXT NOT NULL,
                                               endTime TEXT NOT NULL,
                                               duration REAL
                                           );
                                           """;
        using var command = new SqliteCommand(createCodingSessionsTableSql, connection);
        command.ExecuteNonQuery();
    }
}