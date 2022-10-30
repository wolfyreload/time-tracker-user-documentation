using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class AddProjectInformation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectID",
                table: "TimeCapture",
                type: "INTEGER",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "TaskDescription",
                table: "TimeCapture",
                type: "TEXT",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "TicketNumber",
                table: "TimeCapture",
                type: "TEXT",
                nullable: true
            );

            migrationBuilder.CreateTable(
                name: "Client",
                columns: table =>
                    new
                    {
                        ClientID = table
                            .Column<int>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        ClientName = table.Column<string>(type: "TEXT", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Client", x => x.ClientID);
                }
            );

            migrationBuilder.CreateTable(
                name: "Project",
                columns: table =>
                    new
                    {
                        ProjectID = table
                            .Column<int>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        ClientID = table.Column<int>(type: "INTEGER", nullable: false),
                        ProjectName = table.Column<string>(type: "TEXT", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Project", x => x.ProjectID);
                    table.ForeignKey(
                        name: "FK_Project_Client_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Client",
                        principalColumn: "ClientID",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_TimeCapture_ProjectID",
                table: "TimeCapture",
                column: "ProjectID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Client_ClientName",
                table: "Client",
                column: "ClientName"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Project_ClientID",
                table: "Project",
                column: "ClientID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Project_ProjectName",
                table: "Project",
                column: "ProjectName"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_TimeCapture_Project_ProjectID",
                table: "TimeCapture",
                column: "ProjectID",
                principalTable: "Project",
                principalColumn: "ProjectID"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeCapture_Project_ProjectID",
                table: "TimeCapture"
            );

            migrationBuilder.DropTable(name: "Project");

            migrationBuilder.DropTable(name: "Client");

            migrationBuilder.DropIndex(name: "IX_TimeCapture_ProjectID", table: "TimeCapture");

            migrationBuilder.DropColumn(name: "ProjectID", table: "TimeCapture");

            migrationBuilder.DropColumn(name: "TaskDescription", table: "TimeCapture");

            migrationBuilder.DropColumn(name: "TicketNumber", table: "TimeCapture");
        }
    }
}
