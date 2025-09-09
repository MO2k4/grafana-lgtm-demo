using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using OpenTelemetryDemo.Data;

namespace OpenTelemetryDemo;

public class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        // Use a default connection string for design-time operations
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=OpenTelemetryDemo;Trusted_Connection=true;TrustServerCertificate=true;"
        );

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
