using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace agent_test_be.Infrastructure.Data;

/// <summary>
/// Design-time factory for AppDbContext so EF tools can create the context
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        var configBuilder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory());

        // Try to load API project's appsettings first (common when running tools from solution root)
        var apiSettingsPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "agent-test-be.API", "appsettings.json");
        var apiSettingsEnvPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "agent-test-be.API", $"appsettings.{environment}.json");

        if (File.Exists(apiSettingsPath))
        {
            configBuilder.AddJsonFile(apiSettingsPath, optional: true, reloadOnChange: false);
        }

        if (File.Exists(apiSettingsEnvPath))
        {
            configBuilder.AddJsonFile(apiSettingsEnvPath, optional: true, reloadOnChange: false);
        }

        // Fallback to local appsettings if present
        var localSettingsPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
        var localSettingsEnvPath = Path.Combine(Directory.GetCurrentDirectory(), $"appsettings.{environment}.json");

        if (File.Exists(localSettingsPath))
        {
            configBuilder.AddJsonFile(localSettingsPath, optional: true, reloadOnChange: false);
        }

        if (File.Exists(localSettingsEnvPath))
        {
            configBuilder.AddJsonFile(localSettingsEnvPath, optional: true, reloadOnChange: false);
        }

        configBuilder.AddEnvironmentVariables();
        var configuration = configBuilder.Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? Environment.GetEnvironmentVariable("DefaultConnection")
                               ?? "Host=localhost;Port=5432;Database=AgentTest;Username=postgres;Password=Tatva@123";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(connectionString, b => b.EnableRetryOnFailure());

        return new AppDbContext(optionsBuilder.Options);
    }
}
