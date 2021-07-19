using System;
using System.ComponentModel.DataAnnotations;

namespace Proyecto.Web.Data.Entities
{
    public class PersonalServicio : EntidadBase
    {
        [Key]
        public Guid Id { get; set; }
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }
        public int Numero { get; set; }
        [Required]
        [MaxLength(100)]
        public string DesdeHasta { get; set; }
        public Guid PuestoServicioId { get; set; }
        public Guid PersonalId { get; set; }
        [Required]
        [MaxLength(50)]
        public string Rango { get; set; }
        [Required]
        [MaxLength(150)]
        public string Apellidos { get; set; }
        [Required]
        [MaxLength(150)]
        public string Nombres { get; set; }
        [Required]
        [MaxLength(40)]
        public string Institucion { get; set; }
        public bool Estado { get; set; }
    }
}
