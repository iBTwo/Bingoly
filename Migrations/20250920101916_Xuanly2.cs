using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bingoly.Migrations
{
    /// <inheritdoc />
    public partial class Xuanly2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CorrectTracking",
                table: "Vocabularies",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastStudiedDate",
                table: "Vocabularies",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CorrectTracking",
                table: "Vocabularies");

            migrationBuilder.DropColumn(
                name: "LastStudiedDate",
                table: "Vocabularies");
        }
    }
}
