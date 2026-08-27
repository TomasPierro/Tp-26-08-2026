using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClasesTP.Migrations
{
    /// <inheritdoc />
    public partial class nuevamigracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "titulo",
                table: "Libros",
                newName: "Titulo");

            migrationBuilder.RenameColumn(
                name: "nombre",
                table: "Autores",
                newName: "Nombre");

            migrationBuilder.AddColumn<int>(
                name: "AutorId",
                table: "Libros",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Libros_Autores_AutoresId",
                table: "Libros");

            migrationBuilder.DropIndex(
                name: "IX_Libros_AutoresId",
                table: "Libros");

            migrationBuilder.DropColumn(
                name: "AutorId",
                table: "Libros");

            migrationBuilder.DropColumn(
                name: "AutoresId",
                table: "Libros");

            migrationBuilder.RenameColumn(
                name: "Titulo",
                table: "Libros",
                newName: "titulo");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Autores",
                newName: "nombre");
        }
    }
}
