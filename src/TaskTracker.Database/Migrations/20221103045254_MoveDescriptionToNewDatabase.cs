using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class MoveDescriptionToNewDatabase : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DescriptionID",
                table: "TimeCapture",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0
            );

            migrationBuilder.CreateTable(
                name: "TaskDescription",
                columns: table =>
                    new
                    {
                        DescriptionID = table
                            .Column<int>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        Hash = table.Column<string>(
                            type: "varchar(32)",
                            maxLength: 32,
                            nullable: false
                        ),
                        TaskDescription = table.Column<string>(type: "TEXT", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskDescription", x => x.DescriptionID);
                }
            );

            migrationBuilder.Sql(
                @"
                INSERT INTO TaskDescription (Hash, TaskDescription)
                SELECT DISTINCT '', COALESCE(TaskDescription, '')
                FROM TimeCapture;

                UPDATE TimeCapture
                SET DescriptionID = c.DescriptionID
                FROM (SELECT td.DescriptionID, td.TaskDescription FROM TimeCapture t
                INNER JOIN TaskDescription td ON coalesce(t.TaskDescription, '') = td.TaskDescription) AS c
                WHERE c.TaskDescription = TimeCapture.TaskDescription;

                UPDATE TimeCapture
                SET DescriptionID = 1
                WHERE TaskDescription IS NULL;
            "
            );

            migrationBuilder.CreateIndex(
                name: "IX_TimeCapture_DescriptionID",
                table: "TimeCapture",
                column: "DescriptionID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_TaskDescription_Hash",
                table: "TaskDescription",
                column: "Hash"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_TimeCapture_TaskDescription_DescriptionID",
                table: "TimeCapture",
                column: "DescriptionID",
                principalTable: "TaskDescription",
                principalColumn: "DescriptionID",
                onDelete: ReferentialAction.Cascade
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimeCapture_TaskDescription_DescriptionID",
                table: "TimeCapture"
            );

            migrationBuilder.DropTable(name: "TaskDescription");

            migrationBuilder.DropIndex(name: "IX_TimeCapture_DescriptionID", table: "TimeCapture");

            migrationBuilder.DropColumn(name: "DescriptionID", table: "TimeCapture");
        }
    }
}
