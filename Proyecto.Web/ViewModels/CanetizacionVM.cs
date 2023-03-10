using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.ViewModels
{
    public class CanetizacionVM
    {
        public Guid Id { get; set; }
        public int Codigo { get; set; }
        public DateTime Expiracion { get; set; }
        public string RutaFoto { get; set; }
        public bool Estado { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Cedula { get; set; }
        public string Institucion { get; set; }
        public string Cargo { get; set; }
        public string CodigoNfc { get; set; }
    }
}
