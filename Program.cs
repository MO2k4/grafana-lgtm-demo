using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Instrumentation.AspNetCore;
using OpenTelemetry.Instrumentation.EntityFrameworkCore;
using OpenTelemetry.Instrumentation.Http;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetryDemo.Data;
using OpenTelemetryDemo.Infrastructure;
using OpenTelemetryDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Create custom metrics and activity sources for the application
var meter = new Meter("OpenTelemetryDemo", "1.0.0");
var activitySource = new ActivitySource("OpenTelemetryDemo");

// Add services to the container
builder.Services.AddHttpClient<ExternalApiService>();
builder.Services.AddSingleton<TestContainersService>();

// Initialize TestContainers early to get endpoints
var testContainersService = new TestContainersService(
    LoggerFactory
        .Create(builder => builder.AddConsole())
        .CreateLogger<TestContainersService>()
);

// Start containers if not in production
string otlpEndpoint = "http://localhost:4317";
if (!builder.Environment.IsProduction())
{
    await testContainersService.StartAsync();
    otlpEndpoint = testContainersService.GetOtlpGrpcEndpoint();
}

// Replace the singleton registration with the initialized instance
builder.Services.AddSingleton(testContainersService);

// Configure OpenTelemetry Tracing
builder
    .Services.AddOpenTelemetry()
    .ConfigureResource(resource =>
        resource
            .AddService("OpenTelemetryDemo", "1.0.0")
            .AddAttributes(
                new Dictionary<string, object>
                {
                    ["environment"] = builder.Environment.EnvironmentName,
                    ["service.version"] = "1.0.0",
                }
            )
    )
    .WithTracing(tracing =>
        tracing
            .AddSource("OpenTelemetryDemo")
            .SetSampler(new AlwaysOnSampler())
            .AddAspNetCoreInstrumentation(options =>
            {
                options.RecordException = true;
                options.EnrichWithHttpRequest = (activity, request) =>
                {
                    activity.SetTag("custom.request_size", request.ContentLength);
                };
            })
            .AddHttpClientInstrumentation(options =>
            {
                options.RecordException = true;
                options.EnrichWithHttpRequestMessage = (activity, request) =>
                {
                    activity.SetTag("custom.http.method", request.Method.ToString());
                };
            })
            .AddEntityFrameworkCoreInstrumentation(options =>
            {
                options.SetDbStatementForText = true;
                options.SetDbStatementForStoredProcedure = true;
            })
            .AddOtlpExporter(options =>
            {
                // Configure OTLP endpoint for traces using TestContainers
                options.Endpoint = new Uri(
                    builder.Configuration["OpenTelemetry:OtlpEndpoint"] ?? otlpEndpoint
                );
                options.Protocol = OtlpExportProtocol.Grpc;
            })
    )
    .WithMetrics(metrics =>
        metrics
            .AddMeter("OpenTelemetryDemo")
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddOtlpExporter(options =>
            {
                // Configure OTLP endpoint for metrics using TestContainers
                options.Endpoint = new Uri(
                    builder.Configuration["OpenTelemetry:OtlpEndpoint"] ?? otlpEndpoint
                );
                options.Protocol = OtlpExportProtocol.Grpc;
            })
    );

// Configure Logging with OpenTelemetry
builder.Logging.AddOpenTelemetry(logging =>
    logging.AddOtlpExporter(options =>
    {
        // Configure OTLP endpoint for logs using TestContainers
        options.Endpoint = new Uri(
            builder.Configuration["OpenTelemetry:OtlpEndpoint"] ?? otlpEndpoint
        );
        options.Protocol = OtlpExportProtocol.Grpc;
    })
);

// Add Entity Framework with TestContainers
builder.Services.AddDbContext<ApplicationDbContext>(
    (serviceProvider, options) =>
    {
        var testContainers =
            serviceProvider.GetRequiredService<TestContainersService>();
        var connectionString = builder.Environment.IsProduction()
            ? builder.Configuration.GetConnectionString("DefaultConnection")
            : testContainers.GetSqlConnectionString();

        options.UseSqlServer(connectionString);
        options.ConfigureWarnings(warnings =>
            warnings.Ignore(
                Microsoft
                    .EntityFrameworkCore
                    .Diagnostics
                    .RelationalEventId
                    .PendingModelChangesWarning
            )
        );
    }
);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add custom services
builder.Services.AddSingleton(meter);
builder.Services.AddSingleton(activitySource);

var app = builder.Build();

// Initialize database with TestContainers if not in production
if (!app.Environment.IsProduction())
{
    var testContainers = app.Services.GetRequiredService<TestContainersService>();
    await testContainers.InitializeDatabaseAsync(app.Services);
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Create custom metrics counters
var requestCounter = meter.CreateCounter<long>(
    "custom_requests_total",
    "The total number of requests"
);
var requestDuration = meter.CreateHistogram<double>(
    "custom_request_duration",
    "ms",
    "The duration of requests"
);

// Middleware to track custom metrics
app.Use(
    async (context, next) =>
    {
        var stopwatch = Stopwatch.StartNew();

        requestCounter.Add(
            1,
            new KeyValuePair<string, object?>("endpoint", context.Request.Path)
        );

        await next();

        stopwatch.Stop();
        requestDuration.Record(
            stopwatch.ElapsedMilliseconds,
            new KeyValuePair<string, object?>("endpoint", context.Request.Path),
            new KeyValuePair<string, object?>(
                "status_code",
                context.Response.StatusCode
            )
        );
    }
);

// Health check endpoint
app.MapGet(
        "/health",
        () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow })
    )
    .WithName("HealthCheck")
    .WithOpenApi();

// Products endpoints
app.MapGet(
        "/products",
        async (ApplicationDbContext context, ILogger<Program> logger) =>
        {
            using var activity = activitySource.StartActivity("GetProducts");
            activity?.SetTag("operation", "fetch_all_products");

            logger.LogInformation("Fetching all products");

            var products = await context.Products.ToListAsync();

            activity?.SetTag("products.count", products.Count);
            logger.LogInformation("Retrieved {ProductCount} products", products.Count);

            return Results.Ok(products);
        }
    )
    .WithName("GetProducts")
    .WithOpenApi();

app.MapGet(
        "/products/{id}",
        async (int id, ApplicationDbContext context, ILogger<Program> logger) =>
        {
            using var activity = activitySource.StartActivity("GetProduct");
            activity?.SetTag("operation", "fetch_product_by_id");
            activity?.SetTag("product.id", id);

            logger.LogInformation("Fetching product with ID: {ProductId}", id);

            var product = await context.Products.FindAsync(id);

            if (product == null)
            {
                logger.LogWarning("Product with ID: {ProductId} not found", id);
                activity?.SetTag("product.found", false);
                return Results.NotFound();
            }

            logger.LogInformation("Retrieved product: {ProductName}", product.Name);
            activity?.SetTag("product.found", true);
            activity?.SetTag("product.name", product.Name);

            return Results.Ok(product);
        }
    )
    .WithName("GetProduct")
    .WithOpenApi();

// External API endpoints that demonstrate HTTP instrumentation
app.MapGet(
        "/joke",
        async (ExternalApiService apiService, ILogger<Program> logger) =>
        {
            using var activity = activitySource.StartActivity("GetRandomJoke");
            activity?.SetTag("operation", "fetch_external_joke");

            logger.LogInformation("Getting random joke from external API");

            var joke = await apiService.GetRandomJokeAsync();

            logger.LogInformation("Successfully retrieved joke");

            return Results.Ok(new { source = "external_api", data = joke });
        }
    )
    .WithName("GetRandomJoke")
    .WithOpenApi();

app.MapGet(
        "/fact",
        async (ExternalApiService apiService, ILogger<Program> logger) =>
        {
            using var activity = activitySource.StartActivity("GetRandomFact");
            activity?.SetTag("operation", "fetch_external_fact");

            logger.LogInformation("Getting random fact from external API");

            var fact = await apiService.GetRandomFactAsync();

            logger.LogInformation("Successfully retrieved fact");

            return Results.Ok(new { source = "external_api", data = fact });
        }
    )
    .WithName("GetRandomFact")
    .WithOpenApi();

// Custom trace endpoint for demonstration
app.MapGet(
        "/trace-demo",
        (ILogger<Program> logger) =>
        {
            using var activity = activitySource.StartActivity("TraceDemo");
            activity?.SetTag("demo.operation", "custom_trace_example");

            logger.LogInformation("Starting trace demo");

            // Simulate some work with child activities
            using (var childActivity = activitySource.StartActivity("ChildOperation1"))
            {
                childActivity?.SetTag("child.operation", "data_processing");
                Thread.Sleep(50); // Simulate work
                logger.LogInformation("Completed child operation 1");
            }

            using (var childActivity = activitySource.StartActivity("ChildOperation2"))
            {
                childActivity?.SetTag("child.operation", "data_validation");
                Thread.Sleep(30); // Simulate work
                logger.LogInformation("Completed child operation 2");
            }

            logger.LogInformation("Trace demo completed");

            return Results.Ok(
                new
                {
                    message = "Trace demo completed",
                    timestamp = DateTime.UtcNow,
                    trace_info = new
                    {
                        trace_id = Activity.Current?.TraceId.ToString(),
                        span_id = Activity.Current?.SpanId.ToString(),
                    },
                }
            );
        }
    )
    .WithName("TraceDemo")
    .WithOpenApi();

// Gracefully stop TestContainers on application shutdown
app.Lifetime.ApplicationStopping.Register(async () =>
{
    if (!app.Environment.IsProduction())
    {
        var testContainers = app.Services.GetRequiredService<TestContainersService>();
        await testContainers.StopAsync();
    }
});

app.Run();
