using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto.Web.Data.Entities
{
    public class Empleado : EntidadBase
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(250)]
        public string Nombre { get; set; }
        [Required]
        [MaxLength(250)]
        public string Apellido { get; set; }
        [Required]
        [MaxLength(40)]
        public string Cedula { get; set; }
        public bool Estado { get; set; }
        [NotMapped]
        public string NombreCompleto { get {
                return $"{Nombre} {Apellido}";
        } }
    }
}
