using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bingoly.Migrations
{
    /// <inheritdoc />
    public partial class Xuanly5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DailyStudyRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    StudyDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalStudyDuration = table.Column<TimeSpan>(type: "TEXT", nullable: false),
                    CorrectCount = table.Column<int>(type: "INTEGER", nullable: false),
                    WrongCount = table.Column<int>(type: "INTEGER", nullable: false),
                    VocabulariesAdded = table.Column<int>(type: "INTEGER", nullable: false),
                    ProficientWordsCount = table.Column<int>(type: "INTEGER", nullable: false),
                    NonProficientWordsCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyStudyRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CurrentStreak = table.Column<int>(type: "INTEGER", nullable: false),
                    LongestStreak = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyStudyRecords");

            migrationBuilder.DropTable(
                name: "UserProfiles");
        }
    }
}
