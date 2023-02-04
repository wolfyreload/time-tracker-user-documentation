using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class AddMissingForeignKeysAutoCaptureTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AutoCaptureTemplate_ActivityID",
                table: "AutoCaptureTemplate",
                column: "ActivityID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AutoCaptureTemplate_DescriptionID",
                table: "AutoCaptureTemplate",
                column: "DescriptionID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AutoCaptureTemplate_TicketNumberID",
                table: "AutoCaptureTemplate",
                column: "TicketNumberID"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_AutoCaptureTemplate_Activity_ActivityID",
                table: "AutoCaptureTemplate",
                column: "ActivityID",
                principalTable: "Activity",
                principalColumn: "ActivityID",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_AutoCaptureTemplate_TaskDescription_DescriptionID",
                table: "AutoCaptureTemplate",
                column: "DescriptionID",
                principalTable: "TaskDescription",
                principalColumn: "DescriptionID",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_AutoCaptureTemplate_TicketNumber_TicketNumberID",
                table: "AutoCaptureTemplate",
                column: "TicketNumberID",
                principalTable: "TicketNumber",
                principalColumn: "TicketNumberID",
                onDelete: ReferentialAction.Cascade
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutoCaptureTemplate_Activity_ActivityID",
                table: "AutoCaptureTemplate"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_AutoCaptureTemplate_TaskDescription_DescriptionID",
                table: "AutoCaptureTemplate"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_AutoCaptureTemplate_TicketNumber_TicketNumberID",
                table: "AutoCaptureTemplate"
            );

            migrationBuilder.DropIndex(
                name: "IX_AutoCaptureTemplate_ActivityID",
                table: "AutoCaptureTemplate"
            );

            migrationBuilder.DropIndex(
                name: "IX_AutoCaptureTemplate_DescriptionID",
                table: "AutoCaptureTemplate"
            );

            migrationBuilder.DropIndex(
                name: "IX_AutoCaptureTemplate_TicketNumberID",
                table: "AutoCaptureTemplate"
            );
        }
    }
}
