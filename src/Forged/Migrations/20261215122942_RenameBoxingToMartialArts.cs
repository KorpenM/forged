using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Forged.Migrations
{
    /// <inheritdoc />
    public partial class RenameBoxingToMartialArts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Martial Arts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Boxing");
        }
    }
}
