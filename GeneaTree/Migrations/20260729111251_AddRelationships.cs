using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GeneaTree.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Persons_FatherId",
                table: "Persons",
                column: "FatherId");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_MotherId",
                table: "Persons",
                column: "MotherId");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_SpouseId",
                table: "Persons",
                column: "SpouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_Persons_FatherId",
                table: "Persons",
                column: "FatherId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_Persons_MotherId",
                table: "Persons",
                column: "MotherId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_Persons_SpouseId",
                table: "Persons",
                column: "SpouseId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Persons_Persons_FatherId",
                table: "Persons");

            migrationBuilder.DropForeignKey(
                name: "FK_Persons_Persons_MotherId",
                table: "Persons");

            migrationBuilder.DropForeignKey(
                name: "FK_Persons_Persons_SpouseId",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Persons_FatherId",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Persons_MotherId",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Persons_SpouseId",
                table: "Persons");
        }
    }
}
