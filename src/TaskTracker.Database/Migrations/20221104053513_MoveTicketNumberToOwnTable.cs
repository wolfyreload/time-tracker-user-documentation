using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class MoveTicketNumberToOwnTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TicketNumberID",
                table: "TimeCapture",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0
            );

            migrationBuilder.CreateTable(
                name: "TicketNumber",
                columns: table =>
                    new
                    {
                        TicketNumberID = table
                            .Column<int>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        TicketNumber = table.Column<string>(type: "TEXT", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketNumber", x => x.TicketNumberID);
                }
            );

            migrationBuilder.Sql(
                @"
                    INSERT INTO TicketNumber (TicketNumber)
                    SELECT DISTINCT COALESCE(TicketNumber, '')
                    FROM TimeCapture;

                    UPDATE TimeCapture
                    SET TicketNumberID = c.TicketNumberID
                    FROM 
                    (
                        SELECT tn.TicketNumberID, tn.TicketNumber FROM TimeCapture t
                        INNER JOIN TicketNumber tn ON COALESCE(t.TicketNumber, '') = tn.TicketNumber
                    ) AS c
                    WHERE c.TicketNumber = TimeCapture.TicketNumber;

                    UPDATE TimeCapture
                    SET TicketNumberID = 1
                    WHERE TicketNumber IS NULL;
                "
            );

            migrationBuilder.CreateIndex(
                name: "IX_TimeCapture_TicketNumberID",
                table: "TimeCapture",
                column: "TicketNumberID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_TicketNumber_TicketNumber",
                table: "TicketNumber",
                column: "TicketNumber"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_TimeCapture_TicketNumber_TicketNumberID",
                table: "TimeCapture",
                column: "TicketNumberID",
                principalTable: "TicketNumber",
                principalColumn: "TicketNumberID",
                onDelete: ReferentialAction.Cascade
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeCapture_TicketNumber_TicketNumberID",
                table: "TimeCapture"
            );

            migrationBuilder.DropTable(name: "TicketNumber");

            migrationBuilder.DropIndex(name: "IX_TimeCapture_TicketNumberID", table: "TimeCapture");

            migrationBuilder.DropColumn(name: "TicketNumberID", table: "TimeCapture");
        }
    }
}
