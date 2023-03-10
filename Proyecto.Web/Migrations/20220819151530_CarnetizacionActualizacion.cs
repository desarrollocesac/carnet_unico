using Microsoft.EntityFrameworkCore.Migrations;

namespace Proyecto.Web.Migrations
{
    public partial class CarnetizacionActualizacion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "Altura",
                table: "CarnetizacionSet",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Ancho",
                table: "CarnetizacionSet",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Horizontal",
                table: "CarnetizacionSet",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Vertical",
                table: "CarnetizacionSet",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Altura",
                table: "CarnetizacionSet");

            migrationBuilder.DropColumn(
                name: "Ancho",
                table: "CarnetizacionSet");

            migrationBuilder.DropColumn(
                name: "Horizontal",
                table: "CarnetizacionSet");

            migrationBuilder.DropColumn(
                name: "Vertical",
                table: "CarnetizacionSet");
        }
    }
}
