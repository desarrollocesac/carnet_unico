using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto.Web.Data.Entities
{
    [Table("Instituciones")]
    public class Institucion : EntidadBase
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }
        [MaxLength(20)]
        public string Sigla { get; set; }
        [Required]
        [MaxLength(200)]
        public string Logo { get; set; }
        [MaxLength(40)]
        public string Rnc { get; set; }
        [Required]
        [MaxLength(200)]
        public string Correo { get; set; }
        [MaxLength(200)]
        public string Web { get; set; }
        public bool Estado { get; set; }
    }
}
