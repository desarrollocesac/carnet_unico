using AspNetCoreHero.ToastNotification.Abstractions;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Authorization;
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
    public class SociedadesController : Controller
    {
        private readonly BaseContext _context;
        private readonly INotyfService _notyf;

        public SociedadesController(BaseContext context, INotyfService notyf)
        {
            _context = context;
            _notyf = notyf;
        }

        [Authorize(Policy = "Ver_Institucion")]
        public IActionResult Index() => View();

        [Authorize(Policy = "Ver_Institucion")]
        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.SociedadSet.AsNoTracking()
                                    .Where(x => x.Eliminada == false).ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Ver_Carnet")]
        [HttpGet]
        public async Task<object> VerTodoCarnet(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.SociedadSet.AsNoTracking()
                                    .Where(x => x.Eliminada == false).ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Crear_Institucion")]
        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            var entidad = new Sociedad();
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
                return BadRequest("La Institucion no es válida.");

            entidad.Estado = true;

            _context.SociedadSet.Add(entidad);
            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("La Institucion fue creada.");

            return Ok(entidad);
        }

        [Authorize(Policy = "Editar_Institucion")]
        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var entidad = _context.SociedadSet.First(x => x.Id == key);
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
                return BadRequest("La Institucion no es válida.");

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("La Institución fue actualizada.");

            return Ok();
        }

        [Authorize(Policy = "Eliminar_Institucion")]
        [HttpDelete]
        public async Task Eliminar(Guid key)
        {
            var entidad = await _context.SociedadSet.FirstAsync(x => x.Id == key);

            if (entidad is EntidadBase)
            {
                ((EntidadBase)entidad).Eliminada = true;
                _context.SociedadSet.Attach(entidad);
                _context.Entry(entidad).State = EntityState.Modified;
            }
            else
            {
                _context.SociedadSet.Remove(entidad);
            }

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Warning("La Institución fue eliminada.");
        }


        private string ConseguirNombreUsuarioActual() => HttpContext.User.Identity.Name;

    }
}
