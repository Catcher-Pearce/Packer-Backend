using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Packer.Data.Migrations;

public partial class AddUserProfileMeasurements : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "WeightLbs", table: "AspNetUsers", type: "numeric", nullable: true);
        migrationBuilder.AddColumn<decimal>(
            name: "HeightInches", table: "AspNetUsers", type: "numeric", nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "WeightLbs", table: "AspNetUsers");
        migrationBuilder.DropColumn(name: "HeightInches", table: "AspNetUsers");
    }
}
