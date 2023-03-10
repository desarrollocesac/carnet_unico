using Microsoft.EntityFrameworkCore.Migrations;

namespace Proyecto.Web.Migrations
{
    public partial class ActualizaCarnetizacion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoNfc",
                table: "CarnetizacionSet",
                maxLength: 80,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodigoNfc",
                table: "CarnetizacionSet");
        }
    }
}
