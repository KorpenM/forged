using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Forged.Migrations
{
    /// <inheritdoc />
    public partial class AddActivityGroupNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActivityGroupNotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkoutSessionId = table.Column<int>(type: "int", nullable: false),
                    GroupName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GroupIndex = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityGroupNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityGroupNotes_WorkoutSessions_WorkoutSessionId",
                        column: x => x.WorkoutSessionId,
                        principalTable: "WorkoutSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "ActivityFields",
                keyColumn: "Id",
                keyValue: 10,
                column: "Label",
                value: "");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityGroupNotes_WorkoutSessionId_GroupName_GroupIndex",
                table: "ActivityGroupNotes",
                columns: new[] { "WorkoutSessionId", "GroupName", "GroupIndex" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityGroupNotes");

            migrationBuilder.UpdateData(
                table: "ActivityFields",
                keyColumn: "Id",
                keyValue: 10,
                column: "Label",
                value: "Duration (minutes)");
        }
    }
}
