using CodingTracker.Database;
using CodingTracker.Handlers;
using CodingTracker.Services;
using CodingTracker.UI;
using Dapper;

SqlMapper.AddTypeHandler(new StringToTimeSpanHandler());

var database = new DatabaseInitialization(ConfigurationService.ConnectionString);
database.CreateDatabase();

UserInput.MainMenu();
