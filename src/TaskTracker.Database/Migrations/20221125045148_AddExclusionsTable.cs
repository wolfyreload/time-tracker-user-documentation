using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class AddExclusionsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Exclusion",
                columns: table =>
                    new
                    {
                        ExclusionID = table
                            .Column<int>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        WindowNameLike = table.Column<string>(type: "TEXT", nullable: false),
                        ApplicationNameLike = table.Column<string>(type: "TEXT", nullable: false),
                        IsHideWindowName = table.Column<bool>(type: "INTEGER", nullable: false),
                        IsHideApplicationName = table.Column<bool>(
                            type: "INTEGER",
                            nullable: false
                        ),
                        IsHideScreenshot = table.Column<bool>(type: "INTEGER", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exclusion", x => x.ExclusionID);
                }
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Exclusion");
        }
    }
}
