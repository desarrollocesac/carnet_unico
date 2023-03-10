using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Proyecto.Web.Migrations
{
    public partial class ExcelCarnetViejos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExcelCarnetViejos",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Numero = table.Column<int>(nullable: false),
                    Nombre = table.Column<string>(maxLength: 150, nullable: true),
                    Apellido = table.Column<string>(maxLength: 150, nullable: true),
                    Institucion = table.Column<string>(maxLength: 150, nullable: true),
                    Cargo = table.Column<string>(maxLength: 150, nullable: true),
                    Fecha = table.Column<string>(maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExcelCarnetViejos", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExcelCarnetViejos");
        }
    }
}
