using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto.Web.Data.Entities
{
    [Table("Categoria")]
    public class Categoria : EntidadBase
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; }
        public bool Estado { get; set; }
    }
}
