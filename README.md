# OpenTelemetry .NET Demo

A comprehensive demonstration of OpenTelemetry integration in a .NET 8 Web API application, featuring observability with Grafana LGTM stack (Loki, Grafana, Tempo, Mimir), Entity Framework Core with SQL Server, all managed automatically via TestContainers.

## 🚀 Features

- **Minimal Web API Setup** - Clean .NET 8 minimal API structure
- **OpenTelemetry Integration** - Complete observability with traces, metrics, and logs
- **Grafana LGTM Stack** - Full observability stack managed via TestContainers
- **SQL Server with TestContainers** - Containerized database for development and testing
- **Entity Framework Core** - Database operations with automatic instrumentation
- **HTTP Call Logging** - External API calls with distributed tracing
- **Database Call Logging** - SQL queries and database operations tracking
- **Custom Metrics and Traces** - Application-specific observability data
- **Fully Automated Infrastructure** - No manual Docker commands required

## 🏗️ Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐
│   .NET Web API  │───►│ OpenTelemetry    │───►│ OTLP Collector  │
│                 │    │ Instrumentation  │    │ (TestContainers)│
└─────────────────┘    └──────────────────┘    └─────────────────┘
         │                                              │
         ▼                                              ▼
┌─────────────────┐                            ┌─────────────────┐
│ SQL Server      │                            │ Grafana LGTM    │
│ (TestContainers)│                            │ (TestContainers)│
└─────────────────┘                            │ - Grafana       │
                                               │ - Tempo         │
                                               │ - Loki          │
                                               │ - Prometheus    │
                                               └─────────────────┘
```

## 🛠️ Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Visual Studio Code](https://code.visualstudio.com/) or [Visual Studio 2022](https://visualstudio.microsoft.com/)

## 📦 Dependencies

### Core Packages
- `Microsoft.AspNetCore.App` - ASP.NET Core framework
- `Microsoft.EntityFrameworkCore.SqlServer` - SQL Server provider for EF Core
- `Microsoft.EntityFrameworkCore.Design` - EF Core design-time tools

### OpenTelemetry Packages
- `OpenTelemetry.Extensions.Hosting` - OpenTelemetry hosting extensions
- `OpenTelemetry.Instrumentation.AspNetCore` - ASP.NET Core instrumentation
- `OpenTelemetry.Instrumentation.Http` - HTTP client instrumentation
- `OpenTelemetry.Instrumentation.EntityFrameworkCore` - EF Core instrumentation
- `OpenTelemetry.Exporter.OpenTelemetryProtocol` - OTLP exporter

### TestContainers

- `Testcontainers` - Generic TestContainers support for custom containers
- `Testcontainers.MsSql` - SQL Server TestContainers support

## 🚀 Quick Start

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd otel-demo
   ```

2. **Run the application**
   ```bash
   dotnet run --project OpenTelemetryDemo.csproj
   ```
   
   The application will automatically:
   - Start the Grafana LGTM observability stack container
   - Start a SQL Server container
   - Apply EF Core migrations and seed data
   - Begin collecting telemetry data

3. **Access the services**
   - **Application API**: http://localhost:5085
   - **Swagger UI**: http://localhost:5085/swagger
   - **Grafana Dashboard**: http://localhost:3000 (admin/admin)

> **Note**: All infrastructure is managed by TestContainers - no need for manual Docker commands!

## 🔍 API Endpoints

### Health Check
- `GET /health` - Application health status

### Products (Database Operations)
- `GET /products` - List all products (demonstrates EF Core instrumentation)
- `GET /products/{id}` - Get specific product by ID

### External API Calls (HTTP Instrumentation)
- `GET /joke` - Fetch random joke from external API
- `GET /fact` - Fetch random fact from external API

### Custom Tracing
- `GET /trace-demo` - Demonstrates custom traces and spans

## 📊 Observability Features

### 1. Distributed Tracing

View distributed traces in Grafana → Explore → Tempo:
- HTTP request traces
- Database query traces  
- External API call traces
- Custom application traces

### 2. Metrics

Available metrics in Prometheus/Grafana:
- HTTP request metrics
- Database operation metrics
- Custom application metrics
- Runtime metrics

### 3. Logs

Structured logs available in Grafana → Explore → Loki:
- Application logs
- HTTP request logs
- Database query logs
- Error logs with trace correlation

## 🏃 Testing the Integration

### 1. Generate Some Traffic

```bash
# Health check
curl http://localhost:5000/health

# Database operations
curl http://localhost:5000/products
curl http://localhost:5000/products/1

# External API calls
curl http://localhost:5000/joke
curl http://localhost:5000/fact

# Custom tracing
curl http://localhost:5000/trace-demo
```

### 2. View in Grafana

1. Open http://localhost:3000 (admin/admin)
2. Go to **Explore**
3. Select **Tempo** as data source
4. Run trace queries or search by trace ID
5. Switch to **Loki** to view correlated logs
6. Switch to **Prometheus** to view metrics

## 🗄️ Database

The application uses SQL Server running in a TestContainer:
- Automatically starts when the application runs (non-production environments)
- Database migrations are applied automatically
- Sample data is seeded automatically

### Entity Framework Commands

```bash
# Add a new migration
dotnet ef migrations add <MigrationName>

# Update database
dotnet ef database update

# Remove last migration
dotnet ef migrations remove
```

## ⚙️ Configuration

### appsettings.json
- Connection strings
- OpenTelemetry endpoints
- Logging configuration

### Environment Variables
- `ASPNETCORE_ENVIRONMENT` - Environment name
- `OpenTelemetry__OtlpEndpoint` - OTLP collector endpoint

## 🐳 Container Management

The observability stack is managed automatically by TestContainers:

- **Grafana LGTM Container**: All-in-one observability stack including:
  - **Grafana**: Visualization and dashboards
  - **Tempo**: Distributed tracing backend  
  - **Loki**: Log aggregation
  - **Prometheus**: Metrics storage
  - **OpenTelemetry Collector**: Telemetry data collection and forwarding
- **SQL Server Container**: Database with automatic migrations

## 📈 Custom Metrics

The application includes custom metrics:
- `custom_requests_total` - Total number of requests
- `custom_request_duration` - Request duration histogram

## 🔧 Development

### Adding New Instrumentation

1. Install the appropriate OpenTelemetry package
2. Configure the instrumentation in `Program.cs`
3. Add any necessary configuration

### Creating Custom Traces

```csharp
using var activity = activitySource.StartActivity("OperationName");
activity?.SetTag("custom.tag", "value");
// Your operation here
```

### Creating Custom Metrics

```csharp
var counter = meter.CreateCounter<long>("metric_name", "unit", "description");
counter.Add(1, new KeyValuePair<string, object?>("tag", "value"));
```

## 🧪 Testing

The project structure supports:
- Unit testing with dependency injection
- Integration testing with TestContainers
- End-to-end testing with the full observability stack

## 📝 Troubleshooting

### Common Issues

1. **TestContainers not starting**
   - Ensure Docker Desktop is running
   - Check Docker permissions

2. **OTLP connection issues**
   - Containers are managed automatically by TestContainers
   - Check application logs for container startup issues
   - Verify Docker is running and accessible

3. **Database connection issues**
   - TestContainers handles SQL Server automatically
   - Check application logs for database initialization errors
   - Ensure sufficient Docker resources are available

### Logs

View application logs:
```bash
# Application logs with detailed output
dotnet run --verbosity diagnostic

# Check TestContainers output in application logs
# All container lifecycle events are logged by the application
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📚 References

- [OpenTelemetry .NET Documentation](https://opentelemetry.io/docs/instrumentation/net/)
- [Grafana Documentation](https://grafana.com/docs/)
- [TestContainers .NET](https://testcontainers.com/)
- [TestContainers SQL Server Module](https://testcontainers.com/modules/mssql/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

---

**Note**: This is a demonstration project for educational purposes. For production use, consider additional security, performance, and operational requirements.
