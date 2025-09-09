using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OpenTelemetryDemo.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false
                ),
                Description = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: false
                ),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
            }
        );

        migrationBuilder.InsertData(
            table: "Products",
            columns: new[] { "Id", "CreatedAt", "Description", "Name", "Price" },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(2024, 8, 30, 0, 0, 0, 0, DateTimeKind.Utc),
                    "This is a sample product for demonstration",
                    "Sample Product 1",
                    29.99m,
                },
                {
                    2,
                    new DateTime(2024, 9, 4, 0, 0, 0, 0, DateTimeKind.Utc),
                    "Another sample product for testing",
                    "Sample Product 2",
                    49.99m,
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Products");
    }
}
