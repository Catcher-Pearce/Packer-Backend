using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Packer.Data.Migrations;

public partial class AddSleepingPad : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "sleeping_pad",
            schema: "public",
            columns: table => new
            {
                GearId = table.Column<Guid>(type: "uuid", nullable: false),
                r_value = table.Column<decimal>(type: "numeric", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sleeping_pad", item => item.GearId);
                table.CheckConstraint("CK_sleeping_pad_r_value", "r_value >= 0");
                table.ForeignKey(
                    name: "FK_sleeping_pad_gear_GearId",
                    column: item => item.GearId,
                    principalSchema: "public",
                    principalTable: "gear",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "sleeping_pad", schema: "public");
    }
}
