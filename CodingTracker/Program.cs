using CodingTracker.Database;
using CodingTracker.Services;
using Microsoft.Extensions.Configuration;

var database = new DatabaseInitialization(ConfigurationService.ConnectionString);
database.CreateDatabase();