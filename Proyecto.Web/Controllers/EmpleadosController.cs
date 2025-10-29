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
    public class EmpleadosController : Controller
    {
        private readonly BaseContext _context;
        private readonly INotyfService _notyf;

        public EmpleadosController(BaseContext context, INotyfService notyf)
        {
            _context = context;
            _notyf = notyf;
        }

        [Authorize(Policy = "Ver_Empleado")]
        public IActionResult Index() => View();

        [Authorize(Policy = "Ver_Empleado")]
        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.EmpleadoSet.AsNoTracking()
                                    .Where(x => x.Eliminada == false).ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Ver_Carnet")]
        [HttpGet]
        public async Task<object> VerTodoParaCarnet(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.EmpleadoSet.AsNoTracking()
                                    .Where(x => x.Eliminada == false).ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Crear_Empleado")]
        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            var entidad = new Empleado();
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
                return BadRequest("El Empleado no es válida.");

            entidad.Estado = true;

            var existeCedula = await _context.EmpleadoSet
                .FirstOrDefaultAsync(x => x.Cedula == entidad.Cedula);

            if (existeCedula != null)
                return BadRequest("La cedula no se pueden repetir.");

            _context.EmpleadoSet.Add(entidad);
            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("El Empleado fue creado.");

            return Ok(entidad);
        }

        [Authorize(Policy = "Editar_Empleado")]
        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var entidad = _context.EmpleadoSet.First(x => x.Id == key);
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
                return BadRequest("El Empleado no es válido.");

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("El Empleado fue actualizado.");

            return Ok();
        }

        [Authorize(Policy = "Eliminar_Empleado")]
        [HttpDelete]
        public async Task Eliminar(Guid key)
        {
            var entidad = await _context.EmpleadoSet.FirstAsync(x => x.Id == key);
            var existeCarnet = await _context.CarnetizacionSet
                .FirstOrDefaultAsync(x => x.EmpleadoId == entidad.Id);

            if(existeCarnet == null)
            {
                _context.EmpleadoSet.Remove(entidad);
                await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

                _notyf.Warning("El Empleado fue eliminado.");
            }
            
        }

        private string ConseguirNombreUsuarioActual() => HttpContext.User.Identity.Name;
    }
}
