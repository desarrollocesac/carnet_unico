using System;
using System.ComponentModel.DataAnnotations;

namespace Proyecto.Web.Data.Entities
{
    public abstract class EntidadBase
    {
        [MaxLength(50)]
        public string UsuarioCreacion { get; set; }
        public DateTimeOffset? FechaCreacion { get; set; }
        [MaxLength(50)]
        public string UsuarioModificacion { get; set; }
        public DateTimeOffset? FechaModificacion { get; set; }
        [MaxLength(50)]
        public string UsuarioEliminacion { get; set; }
        public DateTimeOffset? FechaEliminacion { get; set; }
        public bool Eliminada { get; set; }
    }
}
