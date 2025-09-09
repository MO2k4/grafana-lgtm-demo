using Microsoft.EntityFrameworkCore;
using OpenTelemetryDemo.Data;
using Testcontainers.MsSql;

namespace OpenTelemetryDemo.Infrastructure;

public class TestContainersService
{
    private readonly MsSqlContainer? _sqlContainer;
    private readonly ILogger<TestContainersService> _logger;

    public TestContainersService(ILogger<TestContainersService> logger)
    {
        _logger = logger;

        // Only initialize containers in development/testing environments
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        if (environment != "Production")
        {
            _sqlContainer = new MsSqlBuilder()
                .WithImage("mcr.microsoft.com/mssql/server:2019-latest")
                .WithPassword("YourStrong!Passw0rd")
                .WithCleanUp(true)
                .Build();
        }
    }

    public async Task StartAsync()
    {
        if (_sqlContainer != null)
        {
            _logger.LogInformation("Starting SQL Server container...");
            await _sqlContainer.StartAsync();
            _logger.LogInformation("SQL Server container started successfully");
            _logger.LogInformation(
                "Connection string: {ConnectionString}",
                GetSqlConnectionString()
            );
        }
    }

    public async Task StopAsync()
    {
        if (_sqlContainer != null)
        {
            _logger.LogInformation("Stopping SQL Server container...");
            await _sqlContainer.StopAsync();
            _logger.LogInformation("SQL Server container stopped");
        }
    }

    public string GetSqlConnectionString()
    {
        return _sqlContainer?.GetConnectionString()
            ?? throw new InvalidOperationException(
                "SQL Server container is not initialized"
            );
    }

    public async Task InitializeDatabaseAsync(IServiceProvider serviceProvider)
    {
        if (_sqlContainer != null)
        {
            using var scope = serviceProvider.CreateScope();
            var context =
                scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            _logger.LogInformation("Running database migrations...");
            await context.Database.MigrateAsync();
            _logger.LogInformation("Database initialized successfully");
        }
    }

    public void Dispose()
    {
        _sqlContainer?.DisposeAsync().AsTask().Wait();
    }
}
