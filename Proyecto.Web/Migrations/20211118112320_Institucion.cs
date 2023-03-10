using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Proyecto.Web.Migrations
{
    public partial class Institucion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SociedadSet",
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
                    Nombre = table.Column<string>(nullable: true),
                    Estado = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SociedadSet", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SociedadSet");
        }
    }
}
