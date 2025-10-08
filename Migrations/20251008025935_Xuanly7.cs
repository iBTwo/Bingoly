using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bingoly.Migrations
{
    /// <inheritdoc />
    public partial class Xuanly7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VocabulariesAdded",
                table: "DailyStudyRecords");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VocabulariesAdded",
                table: "DailyStudyRecords",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
