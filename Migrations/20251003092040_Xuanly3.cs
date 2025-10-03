using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bingoly.Migrations
{
    /// <inheritdoc />
    public partial class Xuanly3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vocabularies_Categories_CategoryId",
                table: "Vocabularies");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_CorrectCount",
                table: "Vocabularies",
                column: "CorrectCount");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_CorrectTracking",
                table: "Vocabularies",
                column: "CorrectTracking");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_CreatedDate",
                table: "Vocabularies",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_CreatedDate_CorrectTracking",
                table: "Vocabularies",
                columns: new[] { "CreatedDate", "CorrectTracking" });

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_IsFavorite",
                table: "Vocabularies",
                column: "IsFavorite");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_LastStudiedDate",
                table: "Vocabularies",
                column: "LastStudiedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_LastStudiedDate_CorrectTracking_Proficient",
                table: "Vocabularies",
                columns: new[] { "LastStudiedDate", "CorrectTracking", "Proficient" });

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_Proficient",
                table: "Vocabularies",
                column: "Proficient");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_Proficient_CorrectTracking",
                table: "Vocabularies",
                columns: new[] { "Proficient", "CorrectTracking" });

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_Proficient_CreatedDate",
                table: "Vocabularies",
                columns: new[] { "Proficient", "CreatedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_WrongCount",
                table: "Vocabularies",
                column: "WrongCount");

            migrationBuilder.AddForeignKey(
                name: "FK_Vocabularies_Categories_CategoryId",
                table: "Vocabularies",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vocabularies_Categories_CategoryId",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_CorrectCount",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_CorrectTracking",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_CreatedDate",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_CreatedDate_CorrectTracking",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_IsFavorite",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_LastStudiedDate",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_LastStudiedDate_CorrectTracking_Proficient",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_Proficient",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_Proficient_CorrectTracking",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_Proficient_CreatedDate",
                table: "Vocabularies");

            migrationBuilder.DropIndex(
                name: "IX_Vocabularies_WrongCount",
                table: "Vocabularies");

            migrationBuilder.AddForeignKey(
                name: "FK_Vocabularies_Categories_CategoryId",
                table: "Vocabularies",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId");
        }
    }
}
