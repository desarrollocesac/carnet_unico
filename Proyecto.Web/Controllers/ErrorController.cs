using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ErrorInterno(string nombreError, string controlador)
        {
            ViewBag.NombreError = nombreError;
            ViewBag.Controlador = controlador;
            
            return View();
        }
    }
}
