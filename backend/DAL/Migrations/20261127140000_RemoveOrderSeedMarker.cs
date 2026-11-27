using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace OrderTracking.DAL.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261127140000_RemoveOrderSeedMarker")]
public sealed class RemoveOrderSeedMarker : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TABLE order_seed");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE order_seed (completed boolean PRIMARY KEY CHECK (completed));
            INSERT INTO order_seed SELECT true WHERE EXISTS (SELECT 1 FROM "Orders");
            """);
    }
}
