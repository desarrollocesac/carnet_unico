using System;
using System.ComponentModel.DataAnnotations;

namespace Proyecto.Web.Data.Entities
{
    public class Carnetizacion : EntidadBase
    {
        [Key]
        public Guid Id { get; set; }
        public int Codigo { get; set; }
        public DateTime Expiracion { get; set; }
        [MaxLength(200)]
        public string RutaFoto { get; set; }
        [MaxLength(200)]
        public string CarnetFrente { get; set; }
        [MaxLength(200)]
        public string CarnetAtras { get; set; }
        public bool Estado { get; set; }
        public Guid EmpleadoId { get; set; }
        public Empleado Empleado { get; set; }
        public Guid SociedadId { get; set; }
        public Sociedad Sociedad { get; set; }
        public Guid CargoId { get; set; }
        public Cargo Cargo { get; set; }

        //Tamaño y posicion de la foto
        public float? Ancho { get; set; }
        public float? Altura { get; set; }
        public float? Horizontal { get; set; }
        public float? Vertical { get; set; }

        //Registro para el codigo nfc
        [MaxLength(80)]
        public string CodigoNfc { get; set; }
    }
}
