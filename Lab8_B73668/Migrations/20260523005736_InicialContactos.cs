using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Lab8_B73668.Migrations
{
    /// <inheritdoc />
    public partial class InicialContactos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Contactos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Contacto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contactos", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Contactos",
                columns: new[] { "Id", "Contacto", "Nombre" },
                values: new object[,]
                {
                    { 1, "8888-1234", "Maria Rodriguez Vargas" },
                    { 2, "carlos.jimenez@gmail.com", "Carlos Jimenez Mora" },
                    { 3, "7245-9087", "Ana Patricia Solis Mata" },
                    { 4, "jose.castro@ucr.ac.cr", "Jose Andres Castro Ramirez" },
                    { 5, "6112-4458", "Laura Vanessa Mora Quiros" },
                    { 6, "diego.fernandez@hotmail.com", "Diego Alberto Fernandez Acuna" },
                    { 7, "8390-7721", "Sofia Alejandra Brenes Nunez" },
                    { 8, "roberto.vega@outlook.com", "Roberto Esteban Vega Cordero" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Contactos");
        }
    }
}
