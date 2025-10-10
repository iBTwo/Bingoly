using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bingoly.Migrations
{
    /// <inheritdoc />
    public partial class Xuanly10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AutoCapitalizeEnglish",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AutoCapitalizeVietnamese",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AutoFillCefrLevel",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AutoFillPronunciation",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AutoFillWordType",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "DailyStudyTime",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsSoundEnabled",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "NonProficientWords",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProficientWords",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VoiceRate",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VoiceVolume",
                table: "UserProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AutoCapitalizeEnglish",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "AutoCapitalizeVietnamese",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "AutoFillCefrLevel",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "AutoFillPronunciation",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "AutoFillWordType",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "DailyStudyTime",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "IsSoundEnabled",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "NonProficientWords",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "ProficientWords",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "VoiceRate",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "VoiceVolume",
                table: "UserProfiles");
        }
    }
}
