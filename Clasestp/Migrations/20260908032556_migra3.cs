using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClasesTP.Migrations
{
    /// <inheritdoc />
    public partial class migra3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Libros_Autores_AutoresId",
                table: "Libros");

            migrationBuilder.DropIndex(
                name: "IX_Libros_AutoresId",
                table: "Libros");

            migrationBuilder.DropColumn(
                name: "AutoresId",
                table: "Libros");

            migrationBuilder.CreateIndex(
                name: "IX_Libros_AutorId",
                table: "Libros",
                column: "AutorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Libros_Autores_AutorId",
                table: "Libros",
                column: "AutorId",
                principalTable: "Autores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Libros_Autores_AutorId",
                table: "Libros");

            migrationBuilder.DropIndex(
                name: "IX_Libros_AutorId",
                table: "Libros");

            migrationBuilder.AddColumn<int>(
                name: "AutoresId",
                table: "Libros",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Libros_AutoresId",
                table: "Libros",
                column: "AutoresId");

            migrationBuilder.AddForeignKey(
                name: "FK_Libros_Autores_AutoresId",
                table: "Libros",
                column: "AutoresId",
                principalTable: "Autores",
                principalColumn: "Id");
        }
    }
}
