using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Packer.Data.Migrations;

public partial class UseTripLocation : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(name: "address", schema: "public", table: "trip", newName: "Location");

        migrationBuilder.Sql("""
            UPDATE public.trip
            SET "Location" = concat_ws(', ', NULLIF(btrim("Location"), ''), NULLIF(btrim(city), ''), NULLIF(btrim(state), ''))
            WHERE btrim(city) <> '' OR btrim(state) <> '';
            """);

        migrationBuilder.DropColumn(name: "city", schema: "public", table: "trip");
        migrationBuilder.DropColumn(name: "state", schema: "public", table: "trip");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(name: "Location", schema: "public", table: "trip", newName: "address");
        migrationBuilder.AddColumn<string>(
            name: "city", schema: "public", table: "trip", type: "text", nullable: false, defaultValue: "");
        migrationBuilder.AddColumn<string>(
            name: "state", schema: "public", table: "trip", type: "text", nullable: false, defaultValue: "");

        migrationBuilder.Sql("""
            ALTER TABLE public.trip ALTER COLUMN city DROP DEFAULT, ALTER COLUMN state DROP DEFAULT;
            """);
    }
}
