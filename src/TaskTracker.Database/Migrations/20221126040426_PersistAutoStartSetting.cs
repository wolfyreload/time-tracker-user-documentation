using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class PersistAutoStartSetting : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "GlobalConfiguration",
                columns: new[] { "ConfigurationName", "ConfigurationValue" },
                values: new object[] { "IsAutoStartEnabled", "0" }
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GlobalConfiguration",
                keyColumn: "ConfigurationName",
                keyValue: "IsAutoStartEnabled"
            );
        }
    }
}
