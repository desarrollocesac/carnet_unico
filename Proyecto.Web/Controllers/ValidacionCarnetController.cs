using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Entities;
using Proyecto.Web.ViewModels;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Proyecto.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValidacionCarnetController : ControllerBase
    {
        private readonly BaseContext _context;
        //private UserManager<Usuario> _userManager;

        public ValidacionCarnetController(BaseContext context,
            UserManager<Usuario> userManager)
        {
            _context = context;
            //_userManager = userManager;
        }

        // GET api/<ValidacionCarnetController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var entidad = await _context.CarnetizacionSet
                .Include(x => x.Empleado)
                .Include(x => x.Cargo)
                .Include(x => x.Sociedad)
                .FirstOrDefaultAsync(x => x.CodigoNfc == id);
            if (entidad == null)
                return BadRequest("No se encontro el carnet");
            else
            {
                var carnet = new CanetizacionVM
                {
                    Id = entidad.Id,
                    Codigo = entidad.Codigo,
                    Expiracion = entidad.Expiracion,
                    RutaFoto = entidad.RutaFoto,
                    Estado = entidad.Estado,
                    Nombre = entidad.Empleado.Nombre,
                    Apellido = entidad.Empleado.Apellido,
                    Cedula = entidad.Empleado.Cedula,
                    Institucion = entidad.Sociedad.Nombre,
                    Cargo = entidad.Cargo.Nombre,
                    CodigoNfc = entidad.CodigoNfc
                };

                return Ok(carnet);
            }
        }
    }
}
