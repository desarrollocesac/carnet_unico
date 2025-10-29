using AspNetCoreHero.ToastNotification.Abstractions;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto.Web.Common;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Entities;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    public class InstitucionesController : Controller
    {
        private readonly BaseContext _context;
        private readonly UploadFileCommon _upload;
        private readonly DataCommon _common;

        private readonly INotyfService _notyf;

        public InstitucionesController(BaseContext context, INotyfService notyf, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _upload = new UploadFileCommon(webHostEnvironment);
            _common = new DataCommon(context);
            _notyf = notyf;
        }

        [Authorize(Policy = "Ver_Institucion")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = "Ver_Institucion")]
        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.InstitucionSet.ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Ver_Carnet")]
        [HttpGet]
        public async Task<object> VerTodoCarnet(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.InstitucionSet.ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Editar_Institucion")]
        public async Task<IActionResult> Editar()
        {
            var institucion = await _common.GetInstitucionAsync();

            return View(institucion);
        }

        [Authorize(Policy = "Editar_Institucion")]
        [HttpPost]
        public async Task<IActionResult> Editar(Institucion entidad, IFormFile logo)
        {
            entidad.Estado = true;

            if (logo != null)
                entidad.Logo = _upload.SubirFoto(logo, "images/institucion");

            _context.Entry(entidad).State = EntityState.Modified;
            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("La institucion fue actualizado");

            return RedirectToAction("Index");
        }

        private string ConseguirNombreUsuarioActual() => HttpContext.User.Identity.Name;
    }
}
