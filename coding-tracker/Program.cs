using System;
using System.Configuration;


namespace CodingTracker;

public class Program
{
    
    static string connectionString = ConfigurationManager.AppSettings.Get("ConnectionString");
    static void Main(string[] args)
    {
        DatabaseManager db = new DatabaseManager();
        db.CreateTable(connectionString);
        UserInput userInput = new UserInput();
        userInput.MainMenu();
    }
}