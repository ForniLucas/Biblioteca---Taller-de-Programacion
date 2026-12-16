using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace Biblioteca.Datos.EntityFramework.Migraciones
{
    public partial class EntidadesDelDominio : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "libro",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_catalogo = table.Column<string>(nullable: true),
                    isbn = table.Column<string>(nullable: true),
                    titulo = table.Column<string>(nullable: true),
                    autor = table.Column<string>(nullable: true),
                    anio = table.Column<int>(nullable: true),
                    editorial = table.Column<string>(nullable: true),
                    catalogo = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_libro", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(nullable: true),
                    apellido = table.Column<string>(nullable: true),
                    dni = table.Column<string>(nullable: true),
                    email = table.Column<string>(nullable: true),
                    telefono = table.Column<string>(nullable: true),
                    activo = table.Column<bool>(nullable: false),
                    tipo = table.Column<string>(nullable: false),
                    nombre_usuario = table.Column<string>(nullable: true),
                    contrasenia = table.Column<string>(nullable: true),
                    puntaje = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ejemplar",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    estado = table.Column<string>(nullable: false),
                    fecha_inicio = table.Column<DateTime>(type: "date", nullable: false),
                    fecha_fin = table.Column<DateTime>(type: "date", nullable: true),
                    libro_id = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ejemplar", x => x.id);
                    table.ForeignKey(
                        name: "FK_ejemplar_libro_libro_id",
                        column: x => x.libro_id,
                        principalTable: "libro",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "prestamo",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha_inicio = table.Column<DateTime>(type: "date", nullable: false),
                    fecha_vencimiento = table.Column<DateTime>(type: "date", nullable: false),
                    fecha_devolucion = table.Column<DateTime>(type: "date", nullable: true),
                    usuario_id = table.Column<int>(nullable: false),
                    ejemplar_id = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prestamo", x => x.id);
                    table.ForeignKey(
                        name: "FK_prestamo_ejemplar_ejemplar_id",
                        column: x => x.ejemplar_id,
                        principalTable: "ejemplar",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_prestamo_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "aviso",
                columns: table => new
                {
                    id = table.Column<int>(nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha_hora = table.Column<DateTime>(nullable: false),
                    resultado = table.Column<string>(nullable: false),
                    prestamo_id = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aviso", x => x.id);
                    table.ForeignKey(
                        name: "FK_aviso_prestamo_prestamo_id",
                        column: x => x.prestamo_id,
                        principalTable: "prestamo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_aviso_prestamo_id",
                table: "aviso",
                column: "prestamo_id");

            migrationBuilder.CreateIndex(
                name: "IX_ejemplar_libro_id",
                table: "ejemplar",
                column: "libro_id");

            migrationBuilder.CreateIndex(
                name: "IX_prestamo_ejemplar_id",
                table: "prestamo",
                column: "ejemplar_id");

            migrationBuilder.CreateIndex(
                name: "IX_prestamo_usuario_id",
                table: "prestamo",
                column: "usuario_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "aviso");

            migrationBuilder.DropTable(
                name: "prestamo");

            migrationBuilder.DropTable(
                name: "ejemplar");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "libro");
        }
    }
}
