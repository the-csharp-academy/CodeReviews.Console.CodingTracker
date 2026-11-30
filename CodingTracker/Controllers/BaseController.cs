using CodingTracker.Services;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CodingTracker.Controllers;

public class BaseController
{
    private readonly string _connectionString = ConfigurationService.ConnectionString;

    public void ExecuteCommand<T>(T entity, string sql)
    {
        using var connection = new SqliteConnection(_connectionString);
        
        connection.Execute(sql, entity);
    }

    public List<T> ExecuteQuery<T>(string sql)
    {
        using var connection = new SqliteConnection(_connectionString);
        
        return connection.Query<T>(sql).ToList();
    }

    public T? ExecuteQuerySingle<T>(string sql, object? param = null)
    {
        using var connection = new SqliteConnection(_connectionString);

        return connection.Query<T>(sql, param).SingleOrDefault();
    }
}