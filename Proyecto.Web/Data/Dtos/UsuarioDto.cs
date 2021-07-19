using System;
using System.ComponentModel.DataAnnotations;

namespace Proyecto.Web.Data.Dtos
{
    public class UsuarioDto
    {
        public string Id { get; set; }
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        [MaxLength(150, ErrorMessage = "No puede tener mas de 150 caracteres.")]
        public string Nombres { get; set; }
        [MaxLength(200, ErrorMessage = "No puede tener mas de 150 caracteres.")]
        public string Foto { get; set; }
        public string Privilegio { get; set; }
        public Guid? InstitucionId { get; set; }
        public bool PrimerAcceso { get; set; }
        public bool Estado { get; set; }
    }
}
