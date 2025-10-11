using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bingoly.Migrations
{
    /// <inheritdoc />
    public partial class Xuanly11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GoalNonProficientWords",
                table: "DailyStudyRecords",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GoalProficientWords",
                table: "DailyStudyRecords",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GoalStudyMinutes",
                table: "DailyStudyRecords",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoalNonProficientWords",
                table: "DailyStudyRecords");

            migrationBuilder.DropColumn(
                name: "GoalProficientWords",
                table: "DailyStudyRecords");

            migrationBuilder.DropColumn(
                name: "GoalStudyMinutes",
                table: "DailyStudyRecords");
        }
    }
}
