using System;
using System.ComponentModel.DataAnnotations;

namespace Proyecto.Web.Data.Entities
{
    public class Sociedad : EntidadBase
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }
        public bool Estado { get; set; }
    }
}
