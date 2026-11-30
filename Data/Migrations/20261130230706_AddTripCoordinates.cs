using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Packer.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTripCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ElevationFeet",
                schema: "public",
                table: "trip",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                schema: "public",
                table: "trip",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                schema: "public",
                table: "trip",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.Sql("""
                ALTER TABLE public.trip
                    ALTER COLUMN "Latitude" DROP DEFAULT,
                    ALTER COLUMN "Longitude" DROP DEFAULT;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ElevationFeet",
                schema: "public",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "Latitude",
                schema: "public",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "Longitude",
                schema: "public",
                table: "trip");
        }
    }
}
