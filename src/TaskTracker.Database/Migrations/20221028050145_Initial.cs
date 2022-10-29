using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Database.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApplicationInformation",
                columns: table =>
                    new
                    {
                        ApplicationInformationID = table
                            .Column<long>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        Hash = table.Column<string>(
                            type: "varchar(32)",
                            maxLength: 32,
                            nullable: false
                        ),
                        ApplicationName = table.Column<string>(type: "TEXT", nullable: false),
                        ApplicationPath = table.Column<string>(type: "TEXT", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationInformation", x => x.ApplicationInformationID);
                }
            );

            migrationBuilder.CreateTable(
                name: "WindowInformation",
                columns: table =>
                    new
                    {
                        WindowInformationID = table
                            .Column<long>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        Hash = table.Column<string>(
                            type: "varchar(32)",
                            maxLength: 32,
                            nullable: false
                        ),
                        WindowName = table.Column<string>(type: "TEXT", nullable: false)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WindowInformation", x => x.WindowInformationID);
                }
            );

            migrationBuilder.CreateTable(
                name: "TimeCapture",
                columns: table =>
                    new
                    {
                        TimeCaptureID = table
                            .Column<long>(type: "INTEGER", nullable: false)
                            .Annotation("Sqlite:Autoincrement", true),
                        StartTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                        EndTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                        WindowTitleInformationID = table.Column<long>(
                            type: "INTEGER",
                            nullable: false
                        ),
                        ApplicationInformationID = table.Column<long>(
                            type: "INTEGER",
                            nullable: false
                        ),
                        ScreenshotPath = table.Column<string>(type: "TEXT", nullable: true)
                    },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeCapture", x => x.TimeCaptureID);
                    table.ForeignKey(
                        name: "FK_TimeCapture_ApplicationInformation_ApplicationInformationID",
                        column: x => x.ApplicationInformationID,
                        principalTable: "ApplicationInformation",
                        principalColumn: "ApplicationInformationID",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_TimeCapture_WindowInformation_WindowTitleInformationID",
                        column: x => x.WindowTitleInformationID,
                        principalTable: "WindowInformation",
                        principalColumn: "WindowInformationID",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationInformation_Hash",
                table: "ApplicationInformation",
                column: "Hash"
            );

            migrationBuilder.CreateIndex(
                name: "IX_TimeCapture_ApplicationInformationID",
                table: "TimeCapture",
                column: "ApplicationInformationID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_TimeCapture_StartTime",
                table: "TimeCapture",
                column: "StartTime"
            );

            migrationBuilder.CreateIndex(
                name: "IX_TimeCapture_WindowTitleInformationID",
                table: "TimeCapture",
                column: "WindowTitleInformationID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WindowInformation_Hash",
                table: "WindowInformation",
                column: "Hash"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "TimeCapture");

            migrationBuilder.DropTable(name: "ApplicationInformation");

            migrationBuilder.DropTable(name: "WindowInformation");
        }
    }
}
