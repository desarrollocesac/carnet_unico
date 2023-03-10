using AspNetCoreHero.ToastNotification.Abstractions;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    public class CargosController : Controller
    {
        private readonly BaseContext _context;
        private readonly INotyfService _notyf;

        public CargosController(BaseContext context, INotyfService notyf)
        {
            _context = context;
            _notyf = notyf;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.CargoSet.AsNoTracking()
                                    .Where(x => x.Eliminada == false).ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            var entidad = new Cargo();
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
                return BadRequest("El Cargo no es válido.");

            entidad.Estado = true;

            _context.CargoSet.Add(entidad);
            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("El Cargo fue creado.");

            return Ok(entidad);
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var entidad = _context.CargoSet.First(x => x.Id == key);
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
                return BadRequest("El Cargo no es válido.");

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("El Cargo fue actualizado.");

            return Ok();
        }

        [HttpDelete]
        public async Task Eliminar(Guid key)
        {
            var entidad = await _context.CargoSet.FirstAsync(x => x.Id == key);

            if (entidad is EntidadBase)
            {
                ((EntidadBase)entidad).Eliminada = true;
                _context.CargoSet.Attach(entidad);
                _context.Entry(entidad).State = EntityState.Modified;
            }
            else
            {
                _context.CargoSet.Remove(entidad);
            }

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Warning("El Cargo fue eliminado.");
        }


        private string ConseguirNombreUsuarioActual() => HttpContext.User.Identity.Name;

    }
}
