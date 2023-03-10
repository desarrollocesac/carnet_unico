using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Web.Common;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Entities;
using Proyecto.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private UserManager<Usuario> _userManager;
        private SignInManager<Usuario> _signInManager;

        public LoginController(UserManager<Usuario> userManager, SignInManager<Usuario> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [Route("usuarios")]
        [HttpPost]
        public async Task<IActionResult> Login(LoginApiVM usuario)
        {
            var result = new LoginResultadoApiVM();
            
            if (ModelState.IsValid)
            {
                var resultado = await _signInManager.PasswordSignInAsync(usuario.NombreUsuario, usuario.Contrasenia,
                    true, false);

                if (resultado.Succeeded)
                {
                    var entidad = await _userManager.FindByNameAsync(usuario.NombreUsuario);

                    result.IdUsuario = entidad.Id;
                    result.Resultado = true;
                    result.Privilegio = entidad.Privilegio;

                    return Ok(result);
                }
                else
                {
                    return BadRequest("Nombre de usuario o contraseña invalida.");
                }
            }

            return BadRequest("Datos invalidos");
        }
    }
}
