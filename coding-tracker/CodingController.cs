using System.Configuration;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CodingTracker
{
    internal class CodingController
    {
        private readonly string connectionString = ConfigurationManager.AppSettings.Get("ConnectionString");

        internal List<Coding> Get()
        {
            using var connection = new SqliteConnection(connectionString);
            var tableData = connection.Query<Coding>(
                "SELECT Id, COALESCE(Date, '') AS Date, COALESCE(Duration, '') AS Duration FROM coding").ToList();

            if (tableData.Count == 0)
            {
                Console.WriteLine("No records found.");
            }
            Console.WriteLine("\n");
            TableVisualization.ShowTable(tableData);
            return tableData;
        }

        internal void Post(Coding coding)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Execute(
                "INSERT INTO coding (date, duration) VALUES (@Date, @Duration)",
                coding);
        }

        internal Coding? GetById(int id)
        {
            using var connection = new SqliteConnection(connectionString);
            return connection.QuerySingleOrDefault<Coding>(
                "SELECT Id, COALESCE(Date, '') AS Date, COALESCE(Duration, '') AS Duration FROM coding WHERE Id = @Id",
                new { Id = id });
        }

        internal void Delete(int id)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Execute("DELETE FROM coding WHERE Id = @Id", new { Id = id });
        }

        internal void Update(Coding coding)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Execute(
                "UPDATE coding SET date = @Date, duration = @Duration WHERE Id = @Id",
                coding);
        }
    }
}
