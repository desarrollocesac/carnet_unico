using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto.Web.Data.Entities
{
    [Table("ExcelCarnetViejos")]
    public class ExcelCarnetViejos
    {
        [Key]
        public int Id { get; set; }
        public int Numero { get; set; }
        [MaxLength(150)]
        public string Nombre { get; set; }
        [MaxLength(150)]
        public string Apellido { get; set; }
        [MaxLength(150)]
        public string Institucion { get; set; }
        [MaxLength(150)]
        public string Cargo { get; set; }
        [MaxLength(50)]
        public string Fecha { get; set; }
    }
}
