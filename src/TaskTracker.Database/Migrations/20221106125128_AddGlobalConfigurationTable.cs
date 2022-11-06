using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class AddGlobalConfigurationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GlobalConfiguration",
                columns: table =>
                    new
                    {
                        ConfigurationName = table.Column<string>(type: "TEXT", nullable: false),
                        ConfigurationValue = table.Column<string>(type: "TEXT", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalConfiguration", x => x.ConfigurationName);
                }
            );

            migrationBuilder.InsertData(
                table: "GlobalConfiguration",
                columns: new[] { "ConfigurationName", "ConfigurationValue" },
                values: new object[] { "IdleTimeThresholdSeconds", "300" }
            );

            migrationBuilder.InsertData(
                table: "GlobalConfiguration",
                columns: new[] { "ConfigurationName", "ConfigurationValue" },
                values: new object[] { "NoActivityThresholdInSeconds", "180" }
            );

            migrationBuilder.InsertData(
                table: "GlobalConfiguration",
                columns: new[] { "ConfigurationName", "ConfigurationValue" },
                values: new object[] { "ScreenPollIntervalInSeconds", "60" }
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "GlobalConfiguration");
        }
    }
}
