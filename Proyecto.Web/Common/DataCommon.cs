using Microsoft.EntityFrameworkCore;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.Common
{
    public class DataCommon
    {
        private readonly BaseContext _context;

        public DataCommon(BaseContext context)
        {
            _context = context;
        }

        public async Task<Institucion> GetInstitucionAsync()
        {
            var lista = await _context.InstitucionSet.AsNoTracking().ToListAsync();
            if (lista.Any())
            {
                return lista.FirstOrDefault(x => x.Estado);
            }
            else
            {
                var institucion = new Institucion
                {
                    Nombre = "Cuerpo Especializado en Seguridad Aeroportuaria y de la Aviación Civil",
                    Sigla = "CESAC",
                    Logo = "images/profile-13.jpg",
                    Rnc = "000-00000",
                    Correo = "info@cesac.mil.do",
                    Web = "www.cesac.mil.do",
                    Estado = true
                };

                _context.InstitucionSet.Add(institucion);
                await _context.SaveChangesAsync("Usuario");

                return institucion;
            }
        }
    }
}
