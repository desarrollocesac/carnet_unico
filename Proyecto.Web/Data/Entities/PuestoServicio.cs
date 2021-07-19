using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto.Web.Data.Entities
{
    [Table("PuestoServicio")]
    public class PuestoServicio : EntidadBase
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
        public bool Estado { get; set; }
    }
}
