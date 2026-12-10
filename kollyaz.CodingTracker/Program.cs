using kollyaz.CodingTracker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using kollyaz.CodingTracker.Repositories;
using kollyaz.CodingTracker.Interfaces;
using kollyaz.CodingTracker.Controllers;



IConfiguration config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = config.GetConnectionString("DefaultConnection")!;

var services = new ServiceCollection();

services.AddSingleton(new DatabaseController(connectionString));
services.AddSingleton<ICodingRepository, CodingRepository>();
services.AddTransient<CodingController>();
services.AddTransient<UserInterface>();

using var serviceProvider = services.BuildServiceProvider();

var databaseController = serviceProvider.GetRequiredService<DatabaseController>();
databaseController.InitializeDatabase();

var userInterface = serviceProvider.GetRequiredService<UserInterface>();
userInterface.Menu();
