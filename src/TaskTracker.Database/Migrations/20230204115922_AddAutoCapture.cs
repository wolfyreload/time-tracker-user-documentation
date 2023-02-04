using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class AddAutoCapture : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AutoCaptureTemplate",
                columns: table =>
                    new
                    {
                        AutoCaptureTemplateID = table
                            .Column<int>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        WindowNameLike = table.Column<string>(type: "TEXT", nullable: false),
                        ApplicationNameLike = table.Column<string>(type: "TEXT", nullable: false),
                        ActivityID = table.Column<int>(type: "INTEGER", nullable: false),
                        TicketNumberID = table.Column<int>(type: "INTEGER", nullable: false),
                        DescriptionID = table.Column<int>(type: "INTEGER", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutoCaptureTemplate", x => x.AutoCaptureTemplateID);
                }
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AutoCaptureTemplate");
        }
    }
}
