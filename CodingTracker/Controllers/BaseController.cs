using CodingTracker.Services;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CodingTracker.Controllers;

public class BaseController
{
    private readonly string _connectionString = ConfigurationService.ConnectionString;

    protected void ExecuteCommand<T>(T entity, string sql)
    {
        using var connection = new SqliteConnection(_connectionString);
        
        connection.Execute(sql, entity);
    }

    protected List<T> ExecuteQuery<T>(string sql, object? parameters = null)
    {
        using var connection = new SqliteConnection(_connectionString);
        
        return connection.Query<T>(sql, parameters).ToList();
    }

    protected T? ExecuteQuerySingle<T>(string sql, object? param = null)
    {
        using var connection = new SqliteConnection(_connectionString);

        return connection.Query<T>(sql, param).SingleOrDefault();
    }
}