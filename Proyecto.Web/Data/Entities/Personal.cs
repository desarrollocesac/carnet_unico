using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto.Web.Data.Entities
{
    [Table("Personal")]
    public class Personal : EntidadBase
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Rango { get; set; }
        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; }
        [Required]
        [MaxLength(150)]
        public string Apellido { get; set; }
        [MaxLength(50)]
        public string Sexo { get; set; }
        [MaxLength(150)]
        public string Institucion { get; set; }
        [MaxLength(50)]
        public string Grupo { get; set; }
        [MaxLength(50)]
        public string Telefono { get; set; }
        public Guid CategoriaId { get; set; }
        public bool Estado { get; set; }
    }
}
