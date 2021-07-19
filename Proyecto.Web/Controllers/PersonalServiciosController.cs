using AspNetCoreHero.ToastNotification.Abstractions;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    public class PersonalServiciosController : Controller
    {
        private readonly BaseContext _context;
        private readonly INotyfService _notyf;

        public PersonalServiciosController(BaseContext context, INotyfService notyf)
        {
            _context = context;
            _notyf = notyf;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.PersonalServicioSet.AsNoTracking()
                                    .Where(x => x.Eliminada == false).ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            var entidad = new PersonalServicio();
            JsonConvert.PopulateObject(values, entidad);

            var persona = await _context.PersonalSet.FirstOrDefaultAsync(x => x.Id == entidad.PersonalId);

            entidad.Numero = await ConseguirNumero(entidad.Fecha);
            entidad.Rango = persona.Rango;
            entidad.Apellidos = persona.Apellido;
            entidad.Nombres = persona.Nombre;
            entidad.Institucion = persona.Institucion;

            if (!TryValidateModel(entidad))
                return BadRequest("El Personal Servicio no es valido.");

            entidad.Estado = true;

            _context.PersonalServicioSet.Add(entidad);
            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("El Personal Servicio fue creado.");

            return Ok(entidad);
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var entidad = _context.PersonalServicioSet.First(x => x.Id == key);
            JsonConvert.PopulateObject(values, entidad);

            var persona = await _context.PersonalSet.FirstOrDefaultAsync(x => x.Id == entidad.PersonalId);

            entidad.Rango = persona.Rango;
            entidad.Apellidos = persona.Apellido;
            entidad.Nombres = persona.Nombre;
            entidad.Institucion = persona.Institucion;

            if (!TryValidateModel(entidad))
                return BadRequest("El Puesto Servicio no es válido.");

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("El Personal Servicio fue actualizado.");

            return Ok();
        }

        [HttpDelete]
        public async Task Eliminar(Guid key)
        {
            var entidad = await _context.PersonalServicioSet.FirstAsync(x => x.Id == key);

            if (entidad is EntidadBase)
            {
                ((EntidadBase)entidad).Eliminada = true;
                _context.PersonalServicioSet.Attach(entidad);
                _context.Entry(entidad).State = EntityState.Modified;
            }
            else
            {
                _context.PersonalServicioSet.Remove(entidad);
            }

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Warning("El Personal Servico fue eliminado.");
        }

        private async Task<int> ConseguirNumero(DateTime fecha)
        {
            var lista = await _context.PersonalServicioSet.Where(x => x.Fecha.Date == fecha.Date && x.Eliminada == false)
                            .AsNoTracking()
                            .OrderByDescending(x => x.Numero)
                            .ToListAsync();

            if (lista.Any())
            {
                var numero = lista.FirstOrDefault();
                if(numero.Numero > 0)
                {
                    return numero.Numero + 1;
                }
                else
                {
                    return 1;
                }    
            }
            else
            {
                return 1;
            }
        }

        private string ConseguirNombreUsuarioActual() => HttpContext.User.Identity.Name;
    }
}
