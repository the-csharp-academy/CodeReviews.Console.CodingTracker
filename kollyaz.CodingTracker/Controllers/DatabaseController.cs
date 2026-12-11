using Microsoft.Data.Sqlite;
using Dapper;

namespace kollyaz.CodingTracker.Controllers;

internal class DatabaseController
{
    private readonly string _connectionString;

    public DatabaseController(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);

        connection.Open();

        const string createTable = """
                                       CREATE TABLE IF NOT EXISTS CodingSessions(
                                       Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                       StartTime TEXT NOT NULL,
                                       EndTime TEXT NOT NULL
                                   );
                                   """;

        connection.Execute(createTable);
    }

    public SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();

        return connection;
    }
}
