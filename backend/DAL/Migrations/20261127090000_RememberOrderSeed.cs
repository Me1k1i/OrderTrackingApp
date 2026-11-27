using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace OrderTracking.DAL.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261127090000_RememberOrderSeed")]
public sealed class RememberOrderSeed : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE order_seed (completed boolean PRIMARY KEY CHECK (completed));
            INSERT INTO order_seed SELECT true WHERE EXISTS (SELECT 1 FROM "Orders");
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TABLE order_seed");
    }
}
