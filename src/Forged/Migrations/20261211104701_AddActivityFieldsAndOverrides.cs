using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Forged.Migrations
{
    /// <inheritdoc />
    public partial class AddActivityFieldsAndOverrides : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityTypes_AspNetUsers_UserId",
                table: "ActivityTypes");

            migrationBuilder.DeleteData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "Key",
                table: "ActivityDetails");

            migrationBuilder.AddColumn<int>(
                name: "ActivityCategoryId",
                table: "ActivityTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ActivityFieldId",
                table: "ActivityDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GroupIndex",
                table: "ActivityDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ActivityCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityCategories_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ActivityFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActivityTypeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FieldType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityFields_ActivityTypes_ActivityTypeId",
                        column: x => x.ActivityTypeId,
                        principalTable: "ActivityTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActivityFields_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ActivityFieldOverrides",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityFieldId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FieldType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: true),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityFieldOverrides", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityFieldOverrides_ActivityFields_ActivityFieldId",
                        column: x => x.ActivityFieldId,
                        principalTable: "ActivityFields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ActivityFieldOverrides_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ActivityCategories",
                columns: new[] { "Id", "IsDefault", "Name", "UserId" },
                values: new object[,]
                {
                    { 1, true, "Sports", null },
                    { 2, true, "Running", null },
                    { 3, true, "Calisthenics", null },
                    { 4, true, "Strength Training", null },
                    { 5, true, "Martial Arts", null },
                    { 6, true, "Swimming", null },
                    { 7, true, "Cycling", null }
                });

            migrationBuilder.InsertData(
                table: "ActivityFields",
                columns: new[] { "Id", "ActivityTypeId", "FieldType", "GroupName", "IsRequired", "Label", "Name", "SortOrder", "UserId" },
                values: new object[,]
                {
                    { 1, 6, "Text", "Exercise", false, "Exercise", "exercise", 1, null },
                    { 2, 6, "Number", "Exercise", false, "Sets", "sets", 2, null },
                    { 3, 6, "Number", "Exercise", false, "Reps", "reps", 3, null },
                    { 4, 6, "Number", "Exercise", false, "Weight (kg)", "weight", 4, null },
                    { 5, 4, "Number", null, false, "Distance (km)", "distance", 1, null },
                    { 6, 4, "Number", null, false, "Duration (minutes)", "duration", 2, null },
                    { 7, 9, "Number", null, false, "Distance (km)", "distance", 1, null },
                    { 8, 9, "Number", null, false, "Duration (minutes)", "duration", 2, null },
                    { 9, 8, "Number", null, false, "Distance (meters)", "distance", 1, null },
                    { 10, 8, "Number", null, false, "Duration (minutes)", "duration", 2, null },
                    { 11, 1, "Number", null, false, "Duration (minutes)", "duration", 1, null },
                    { 12, 1, "Text", null, false, "Opponent", "opponent", 2, null },
                    { 13, 1, "Text", null, false, "Result", "result", 3, null },
                    { 14, 2, "Number", null, false, "Duration (minutes)", "duration", 1, null },
                    { 15, 2, "Number", null, false, "Points scored", "points", 2, null },
                    { 16, 3, "Number", null, false, "Duration (minutes)", "duration", 1, null },
                    { 17, 3, "Text", null, false, "Opponent", "opponent", 2, null },
                    { 18, 5, "Text", "Exercise", false, "Exercise", "exercise", 1, null },
                    { 19, 5, "Number", "Exercise", false, "Sets", "sets", 2, null },
                    { 20, 5, "Number", "Exercise", false, "Reps", "reps", 3, null },
                    { 21, 7, "Number", null, false, "Rounds", "rounds", 1, null },
                    { 22, 7, "Number", null, false, "Duration (minutes)", "duration", 2, null }
                });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivityCategoryId", "Name" },
                values: new object[] { 1, "Football" });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ActivityCategoryId", "Name" },
                values: new object[] { 1, "Basketball" });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ActivityCategoryId", "Name" },
                values: new object[] { 1, "Tennis" });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "ActivityCategoryId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ActivityCategoryId", "Name" },
                values: new object[] { 3, "Calisthenics" });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ActivityCategoryId", "Name" },
                values: new object[] { 4, "Strength Training" });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ActivityCategoryId", "Name" },
                values: new object[] { 5, "Boxing" });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ActivityCategoryId", "Name" },
                values: new object[] { 6, "Swimming" });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ActivityCategoryId", "Name" },
                values: new object[] { 7, "Cycling" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityTypes_ActivityCategoryId",
                table: "ActivityTypes",
                column: "ActivityCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityDetails_ActivityFieldId",
                table: "ActivityDetails",
                column: "ActivityFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityCategories_UserId",
                table: "ActivityCategories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityFieldOverrides_ActivityFieldId",
                table: "ActivityFieldOverrides",
                column: "ActivityFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityFieldOverrides_UserId_ActivityFieldId",
                table: "ActivityFieldOverrides",
                columns: new[] { "UserId", "ActivityFieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityFields_ActivityTypeId",
                table: "ActivityFields",
                column: "ActivityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityFields_UserId",
                table: "ActivityFields",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityDetails_ActivityFields_ActivityFieldId",
                table: "ActivityDetails",
                column: "ActivityFieldId",
                principalTable: "ActivityFields",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityTypes_ActivityCategories_ActivityCategoryId",
                table: "ActivityTypes",
                column: "ActivityCategoryId",
                principalTable: "ActivityCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityTypes_AspNetUsers_UserId",
                table: "ActivityTypes",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityDetails_ActivityFields_ActivityFieldId",
                table: "ActivityDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivityTypes_ActivityCategories_ActivityCategoryId",
                table: "ActivityTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivityTypes_AspNetUsers_UserId",
                table: "ActivityTypes");

            migrationBuilder.DropTable(
                name: "ActivityCategories");

            migrationBuilder.DropTable(
                name: "ActivityFieldOverrides");

            migrationBuilder.DropTable(
                name: "ActivityFields");

            migrationBuilder.DropIndex(
                name: "IX_ActivityTypes_ActivityCategoryId",
                table: "ActivityTypes");

            migrationBuilder.DropIndex(
                name: "IX_ActivityDetails_ActivityFieldId",
                table: "ActivityDetails");

            migrationBuilder.DropColumn(
                name: "ActivityCategoryId",
                table: "ActivityTypes");

            migrationBuilder.DropColumn(
                name: "ActivityFieldId",
                table: "ActivityDetails");

            migrationBuilder.DropColumn(
                name: "GroupIndex",
                table: "ActivityDetails");

            migrationBuilder.AddColumn<string>(
                name: "Key",
                table: "ActivityDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Gym");

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Home Workout");

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Calisthenics");

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Cycling");

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "Name",
                value: "Yoga");

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "Name",
                value: "Team Sport");

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 8,
                column: "Name",
                value: "Tennis");

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: 9,
                column: "Name",
                value: "Swimming");

            migrationBuilder.InsertData(
                table: "ActivityTypes",
                columns: new[] { "Id", "IsDefault", "Name", "UserId" },
                values: new object[] { 10, true, "Other", null });

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityTypes_AspNetUsers_UserId",
                table: "ActivityTypes",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
