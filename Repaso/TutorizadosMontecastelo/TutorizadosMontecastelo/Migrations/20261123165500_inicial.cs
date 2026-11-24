using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TutorizadosMontecastelo.Migrations
{
    /// <inheritdoc />
    public partial class inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Profesores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profesores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Alumnos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Apellido2 = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Aficciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ObservacionesInternas = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProfesorId = table.Column<int>(type: "int", nullable: true),
                    FotoContenido = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    FotoMimeType = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alumnos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Alumnos_Profesores_ProfesorId",
                        column: x => x.ProfesorId,
                        principalTable: "Profesores",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Profesores",
                columns: new[] { "Id", "Apellido", "Nombre" },
                values: new object[,]
                {
                    { 1, "Gómez", "Carlos" },
                    { 2, "Ramírez", "Ana" }
                });

            migrationBuilder.InsertData(
                table: "Alumnos",
                columns: new[] { "Id", "Aficciones", "Apellido", "Apellido2", "Direccion", "FechaNacimiento", "FotoContenido", "FotoMimeType", "Nombre", "Observaciones", "ObservacionesInternas", "ProfesorId" },
                values: new object[,]
                {
                    { 1, "Fútbol, lectura", "Pérez", "García", "Calle Falsa 123", new DateTime(2005, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Juan", "Alumno destacado en matemáticas.", "Requiere seguimiento adicional en ciencias.", 1 },
                    { 2, "Música, pintura", "López", "Martínez", "Avenida Siempre Viva 456", new DateTime(2006, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "María", "Participa activamente en actividades extracurriculares.", "Necesita mejorar la asistencia a clases.", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alumnos_ProfesorId",
                table: "Alumnos",
                column: "ProfesorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alumnos");

            migrationBuilder.DropTable(
                name: "Profesores");
        }
    }
}
