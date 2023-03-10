using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Proyecto.Web.Migrations
{
    public partial class Cargo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "SociedadSet",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext CHARACTER SET utf8mb4",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "CargoSet",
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
                    Nombre = table.Column<string>(maxLength: 200, nullable: false),
                    Estado = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CargoSet", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CargoSet");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "SociedadSet",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 200);
        }
    }
}
