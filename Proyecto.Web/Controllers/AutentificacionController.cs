using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Web.Common;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Entities;
using Proyecto.Web.ManipulacionImagen;
using Proyecto.Web.ViewModels;
using System.Net.Http;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    public class AutentificacionController : Controller
    {
        private readonly BaseContext _context;
        private readonly UploadFileCommon _uploadFile;
        private UserManager<Usuario> _userManager;
        private SignInManager<Usuario> _signInManager;

        private readonly DataCommon _dataCommon;

        //public AutentificacionController()
        //{

        //}

        public AutentificacionController(BaseContext context, IWebHostEnvironment webHostEnvironment,
            UserManager<Usuario> userManager, SignInManager<Usuario> signInManager)
        {
            _context = context;
            _uploadFile = new UploadFileCommon(webHostEnvironment);
            _userManager = userManager;
            _signInManager = signInManager;
            _dataCommon = new DataCommon(context);

        }


        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl)
        {
            //ViewBag.Institucion = await ConseguirInstitucionAsync();

            LoginViewModel login = new LoginViewModel();
            login.ReturnUrl = returnUrl;

            return View(login);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel usuario)
        {
            //usuario.NombreUsuario = "usuario";
            //usuario.Contrasenia = "usuario";

            if (ModelState.IsValid)
            {
                var resultado = await _signInManager.PasswordSignInAsync(usuario.NombreUsuario, usuario.Contrasenia,
                    usuario.RememberMe, false);

                if (resultado.Succeeded)
                {
                    var entidad = await _userManager.FindByNameAsync(usuario.NombreUsuario);

                    if (entidad.Privilegio == "Administrador")
                    {
                        if (!entidad.PrimerAcceso)
                            return RedirectToAction("PrimerAcceso", "Usuarios");

                        //return Redirect(usuario.ReturnUrl ?? "/Carnetizaciones/Index");

                        return RedirectToAction("Index", "Carnetizaciones");
                    }
                    else
                    {
                        return RedirectToAction("Login");
                    }
                }
                else
                {

                }
            }

            return RedirectToAction("Login");
        }

        public IActionResult RecuperarContrasenia()
        {
            return View();
        }

        //public async Task<IActionResult> Salir(string logoutId)
        //{
        //    await _signInManager.SignOutAsync();

        //    var logoutRequest = await 

        //    return RedirectToAction("Login");
        //}

        public IActionResult Logout()
        {
            //await HttpContext.SignOutAsync("Cookies");

            //var logoutUrl = $"https://pga.appcesac.com/Autentificacion/Logout";

            //return Redirect(logoutUrl);

            return SignOut("Cookies", "oidc");
        }

        //private async Task<Institucion> ConseguirInstitucionAsync()
        //{
        //    return await _dataCommon.GetInstitucionAsync();
        //}
    }
}
