using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class AddActivity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeCapture_Project_ProjectID",
                table: "TimeCapture"
            );

            migrationBuilder.DropIndex(name: "IX_TimeCapture_ProjectID", table: "TimeCapture");

            migrationBuilder.DropColumn(name: "ProjectID", table: "TimeCapture");

            migrationBuilder.AddColumn<int>(
                name: "ActivityID",
                table: "TimeCapture",
                type: "INTEGER",
                nullable: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_TimeCapture_ProjectID",
                table: "TimeCapture",
                column: "ActivityID"
            );

            migrationBuilder.CreateTable(
                name: "Activity",
                columns: table =>
                    new
                    {
                        ActivityID = table
                            .Column<int>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        ProjectID = table.Column<int>(type: "INTEGER", nullable: false),
                        ActivityName = table.Column<string>(type: "TEXT", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activity", x => x.ActivityID);
                    table.ForeignKey(
                        name: "FK_Activity_Project_ProjectID",
                        column: x => x.ProjectID,
                        principalTable: "Project",
                        principalColumn: "ProjectID",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Activity_ActivityName",
                table: "Activity",
                column: "ActivityName"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Activity_ProjectID",
                table: "Activity",
                column: "ProjectID"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_TimeCapture_Activity_ActivityID",
                table: "TimeCapture",
                column: "ActivityID",
                principalTable: "Activity",
                principalColumn: "ActivityID"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeCapture_Activity_ActivityID",
                table: "TimeCapture"
            );

            migrationBuilder.DropTable(name: "Activity");

            migrationBuilder.DropIndex(name: "IX_TimeCapture_ActivityID", table: "TimeCapture");

            migrationBuilder.DropColumn(name: "ActivityID", table: "TimeCapture");

            migrationBuilder.AddColumn<int>(
                name: "ProjectID",
                table: "TimeCapture",
                type: "INTEGER",
                nullable: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_TimeCapture_ProjectID",
                table: "TimeCapture",
                column: "ProjectID"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_TimeCapture_Project_ProjectID",
                table: "TimeCapture",
                column: "ProjectID",
                principalTable: "Project",
                principalColumn: "ProjectID"
            );
        }
    }
}
