using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Proyecto.Web.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BaseContext _context;

        public HomeController(ILogger<HomeController> logger,
            BaseContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            //var tokenAcceso = await HttpContext.GetTokenAsync("access_token");

            //var client = new HttpClient();
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenAcceso);
            //var contenido = await client.GetStringAsync($"https://localhost:7255/api/Usuarios/ConseguirPermisosPorUsuarioIdConSiglasApp/10b1b281-9965-4d4f-8454-0784dfaf3d88/SCC");

            //List<PermisosDto> permisos = JsonConvert.DeserializeObject<List<PermisosDto>>(contenido);

            ////return View(permisos);

            //var carnetizacion = _context.CarnetizacionSet.FirstOrDefault();
            //if (carnetizacion != null)
            //    ViewBag.Codigo = carnetizacion.Codigo.ToString();
            //else
            //    ViewBag.Codigo = "No hay carnetizaciones";

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
