using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Proyecto.Web.Migrations
{
    public partial class InstitucionconEntidadBase : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Eliminada",
                table: "Instituciones",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FechaCreacion",
                table: "Instituciones",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FechaEliminacion",
                table: "Instituciones",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FechaModificacion",
                table: "Instituciones",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsuarioCreacion",
                table: "Instituciones",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsuarioEliminacion",
                table: "Instituciones",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsuarioModificacion",
                table: "Instituciones",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Eliminada",
                table: "Instituciones");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Instituciones");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "Instituciones");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Instituciones");

            migrationBuilder.DropColumn(
                name: "UsuarioCreacion",
                table: "Instituciones");

            migrationBuilder.DropColumn(
                name: "UsuarioEliminacion",
                table: "Instituciones");

            migrationBuilder.DropColumn(
                name: "UsuarioModificacion",
                table: "Instituciones");
        }
    }
}
