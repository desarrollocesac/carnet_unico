using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Proyecto.Web.Migrations
{
    public partial class Carnet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmpleadoSet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UsuarioCreacion = table.Column<string>(maxLength: 50, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(nullable: true),
                    UsuarioModificacion = table.Column<string>(maxLength: 50, nullable: true),
                    FechaModificacion = table.Column<DateTimeOffset>(nullable: true),
                    UsuarioEliminacion = table.Column<string>(maxLength: 50, nullable: true),
                    FechaEliminacion = table.Column<DateTimeOffset>(nullable: true),
                    Eliminada = table.Column<bool>(nullable: false),
                    Nombre = table.Column<string>(maxLength: 250, nullable: false),
                    Estado = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpleadoSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CarnetizacionSet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UsuarioCreacion = table.Column<string>(maxLength: 50, nullable: true),
                    FechaCreacion = table.Column<DateTimeOffset>(nullable: true),
                    UsuarioModificacion = table.Column<string>(maxLength: 50, nullable: true),
                    FechaModificacion = table.Column<DateTimeOffset>(nullable: true),
                    UsuarioEliminacion = table.Column<string>(maxLength: 50, nullable: true),
                    FechaEliminacion = table.Column<DateTimeOffset>(nullable: true),
                    Eliminada = table.Column<bool>(nullable: false),
                    Codigo = table.Column<int>(nullable: false),
                    Expiracion = table.Column<DateTime>(nullable: false),
                    RutaFoto = table.Column<string>(maxLength: 200, nullable: true),
                    CarnetFrente = table.Column<string>(maxLength: 200, nullable: true),
                    CarnetAtras = table.Column<string>(maxLength: 200, nullable: true),
                    Estado = table.Column<bool>(nullable: false),
                    EmpleadoId = table.Column<Guid>(nullable: false),
                    SociedadId = table.Column<Guid>(nullable: false),
                    CargoId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarnetizacionSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CarnetizacionSet_CargoSet_CargoId",
                        column: x => x.CargoId,
                        principalTable: "CargoSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CarnetizacionSet_EmpleadoSet_EmpleadoId",
                        column: x => x.EmpleadoId,
                        principalTable: "EmpleadoSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CarnetizacionSet_SociedadSet_SociedadId",
                        column: x => x.SociedadId,
                        principalTable: "SociedadSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarnetizacionSet_CargoId",
                table: "CarnetizacionSet",
                column: "CargoId");

            migrationBuilder.CreateIndex(
                name: "IX_CarnetizacionSet_EmpleadoId",
                table: "CarnetizacionSet",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_CarnetizacionSet_SociedadId",
                table: "CarnetizacionSet",
                column: "SociedadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarnetizacionSet");

            migrationBuilder.DropTable(
                name: "EmpleadoSet");
        }
    }
}
