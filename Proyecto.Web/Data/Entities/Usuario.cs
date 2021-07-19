using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace Proyecto.Web.Data.Entities
{
    public class Usuario : IdentityUser
    {
        [MaxLength(150)]
        public string Nombres { get; set; }
        [MaxLength(200)]
        public string Foto { get; set; }
        [MaxLength(50)]
        public string Privilegio { get; set; }
        public Guid? InstitucionId { get; set; }
        public bool PrimerAcceso { get; set; }
        public bool Estado { get; set; }
    }
}
