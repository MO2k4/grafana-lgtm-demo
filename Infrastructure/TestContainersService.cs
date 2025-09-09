using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.EntityFrameworkCore;
using OpenTelemetryDemo.Data;
using Testcontainers.MsSql;

namespace OpenTelemetryDemo.Infrastructure;

public class TestContainersService
{
    private readonly MsSqlContainer? _sqlContainer;
    private readonly IContainer? _grafanaLgtmContainer;
    private readonly ILogger<TestContainersService> _logger;

    public TestContainersService(ILogger<TestContainersService> logger)
    {
        _logger = logger;

        // Only initialize containers in development/testing environments
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        if (environment != "Production")
        {
            // SQL Server container
            _sqlContainer = new MsSqlBuilder()
                .WithImage("mcr.microsoft.com/mssql/server:2019-latest")
                .WithPassword("YourStrong!Passw0rd")
                .WithCleanUp(true)
                .Build();

            // Grafana LGTM container (All-in-one observability stack)
            _grafanaLgtmContainer = new ContainerBuilder()
                .WithImage("grafana/otel-lgtm:latest")
                .WithName("otel-lgtm-testcontainer")
                .WithPortBinding(3000, 3000) // Grafana UI
                .WithPortBinding(4317, 4317) // OTLP gRPC receiver
                .WithPortBinding(4318, 4318) // OTLP HTTP receiver
                .WithEnvironment("GF_SECURITY_ADMIN_PASSWORD", "admin")
                .WithWaitStrategy(
                    Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(3000)
                )
                .WithWaitStrategy(
                    Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(4317)
                )
                .WithCleanUp(true)
                .Build();
        }
    }

    public async Task StartAsync()
    {
        if (_grafanaLgtmContainer != null)
        {
            _logger.LogInformation(
                "Starting Grafana LGTM observability stack container..."
            );
            await _grafanaLgtmContainer.StartAsync();
            _logger.LogInformation("Grafana LGTM container started successfully");
            _logger.LogInformation("Grafana UI available at: http://localhost:3000");
            _logger.LogInformation("OTLP gRPC endpoint: http://localhost:4317");
            _logger.LogInformation("OTLP HTTP endpoint: http://localhost:4318");
        }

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
        if (_grafanaLgtmContainer != null)
        {
            _logger.LogInformation("Stopping Grafana LGTM container...");
            await _grafanaLgtmContainer.StopAsync();
            _logger.LogInformation("Grafana LGTM container stopped");
        }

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

    public string GetOtlpGrpcEndpoint()
    {
        return _grafanaLgtmContainer != null
            ? $"http://{_grafanaLgtmContainer.Hostname}:{_grafanaLgtmContainer.GetMappedPublicPort(4317)}"
            : "http://localhost:4317";
    }

    public string GetOtlpHttpEndpoint()
    {
        return _grafanaLgtmContainer != null
            ? $"http://{_grafanaLgtmContainer.Hostname}:{_grafanaLgtmContainer.GetMappedPublicPort(4318)}"
            : "http://localhost:4318";
    }

    public string GetGrafanaUrl()
    {
        return _grafanaLgtmContainer != null
            ? $"http://{_grafanaLgtmContainer.Hostname}:{_grafanaLgtmContainer.GetMappedPublicPort(3000)}"
            : "http://localhost:3000";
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
        try
        {
            _grafanaLgtmContainer?.DisposeAsync().AsTask().Wait();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error disposing Grafana LGTM container");
        }

        try
        {
            _sqlContainer?.DisposeAsync().AsTask().Wait();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error disposing SQL Server container");
        }
    }
}
