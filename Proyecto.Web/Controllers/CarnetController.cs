using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto.Web.Data;
using Proyecto.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarnetController : ControllerBase
    {
        // Este controlador es para que se actualice la canetizacion 
        private readonly BaseContext _context;

        public CarnetController(BaseContext context)
        {
            _context = context;
        }

        [Route("Buscar")]
        [HttpGet]
        public async Task<IActionResult> BuscarPorNombreOApellido(string texto)
        {
            var empleado = await _context.EmpleadoSet.FirstOrDefaultAsync(x => x.Cedula == texto);
            if (empleado == null)
                return BadRequest("La cedula no fue encontrada");

            var entidad = await _context.CarnetizacionSet.FirstOrDefaultAsync(x => x.EmpleadoId == empleado.Id);
            if (entidad == null)
                return BadRequest("No existe carnet");

            return Ok(entidad);
        }


        [Route("AgregarNfc")]
        [HttpPost]
        public async Task<IActionResult> AgregarNfc(ActualizacionCarnetVM actualizacion)
        {
            var carnet = await _context.CarnetizacionSet.FirstOrDefaultAsync(x => x.Id == actualizacion.IdCarnet);
            if (carnet != null)
            {
                carnet.CodigoNfc = actualizacion.Nfc;
                carnet.Estado = true;
                await _context.SaveChangesAsync();

                return Ok("Actualizado");
            }
            else
                return BadRequest("El carnet no existe.");
        }
    }
}
