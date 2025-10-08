using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bingoly.Migrations
{
    /// <inheritdoc />
    public partial class Xuanly9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastPracticedDate",
                table: "Vocabularies",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_LastPracticedDate",
                table: "Vocabularies",
                column: "LastPracticedDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_LastPracticedDate",
                table: "Vocabularies");

            migrationBuilder.DropColumn(
                name: "LastPracticedDate",
                table: "Vocabularies");
        }
    }
}
