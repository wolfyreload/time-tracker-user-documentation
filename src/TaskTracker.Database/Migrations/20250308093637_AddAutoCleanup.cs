using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddAutoCleanup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "GlobalConfiguration",
                columns: new[] { "ConfigurationName", "ConfigurationValue" },
                values: new object[,] 
                {
                    { "DatabaseRetentionDays", "365" },
                    { "ScreenshotRetentionDays", "30" },
                    { "DeleteScreenshots", "0" },
                    { "DeleteTimeEntries", "0" }
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GlobalConfiguration",
                keyColumn: "ConfigurationName",
                keyValues: new object[] 
                { 
                    "DatabaseRetentionDays",
                    "ScreenshotRetentionDays",
                    "DeleteScreenshots",
                    "DeleteTimeEntries"
                }
            );
        }
    }
}
