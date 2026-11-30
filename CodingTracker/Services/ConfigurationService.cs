using Microsoft.Extensions.Configuration;

namespace CodingTracker.Services;

public static class ConfigurationService
{
    public static string ConnectionString => new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json")
        .Build()
        .GetConnectionString("DefaultConnection")!;
}