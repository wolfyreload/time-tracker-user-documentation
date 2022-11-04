using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class RemoveTaskDescriptionAndTicketNumberFromTimeCapture : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "TaskDescription", table: "TimeCapture");

            migrationBuilder.DropColumn(name: "TicketNumber", table: "TimeCapture");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
