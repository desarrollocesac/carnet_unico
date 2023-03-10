using AutoMapper;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto.Web.Common;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Dtos;
using Proyecto.Web.Data.Entities;
using Proyecto.Web.ViewModels;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    //[Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly IMapper _mapper;
        private readonly BaseContext _context;

        private readonly UploadFileCommon _upload;
        private readonly DataCommon _dataCommon;

        public UsuariosController(UserManager<Usuario> userManager, IMapper mapper,
            BaseContext context, IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _mapper = mapper;
            _context = context;
            _upload = new UploadFileCommon(webHostEnvironment);
            _dataCommon = new DataCommon(context);
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var usuarioActual = await UsuarioAutentificado();

            var lista = await _userManager.Users.Where(x => x.Id != usuarioActual.Id)
                            .OrderBy(x => x.UserName).ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        public async Task<IActionResult> NuevoEditar(string id)
        {
            if (id == null)
            {
                ViewBag.PasswordSoloLectura = false;
                return View(new UsuarioDto());
            }
            else
            {
                ViewBag.PasswordSoloLectura = true;
                var usuario = await _userManager.FindByIdAsync(id);
                var usuarioDto = _mapper.Map<UsuarioDto>(usuario);
                return View(usuarioDto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(UsuarioDto usuario, IFormFile fotousuario)
        {
            if (usuario == null)
            {
                return RedirectToAction("ErrorInterno", "Error", 
                    new { nombreError = "El usuario esta sin datos.", controlador = "Usuarios" });
            }

            if (fotousuario != null)
            {
                var ruta = "images/usuarios";
                usuario.Foto = _upload.SubirFoto(fotousuario, ruta);
            }
            else
            {
                usuario.Foto = "images/usuarios/profile-13.jpg";
            }

            if (usuario.Id == null)
            {
                usuario.InstitucionId = await ConseguirInstitucionIdAsync();
                usuario.PrimerAcceso = false;

                var entidad = _mapper.Map<Usuario>(usuario);
                entidad.Id = Guid.NewGuid().ToString();

                if (!TryValidateModel(entidad))
                {
                    return RedirectToAction("ErrorInterno", "Error",
                        new { nombreError = "Usuario no valido.", controlador = "Usuarios" });
                }

                var resultado = await _userManager.CreateAsync(entidad, usuario.Password);
                if (!resultado.Succeeded)
                {
                    foreach (var error in resultado.Errors)
                    {
                        ModelState.TryAddModelError(error.Code, error.Description);
                    }

                    return RedirectToAction("ErrorInterno", "Error",
                        new { nombreError = "No se pudo crear el usuario.", controlador = "Usuarios" });
                }

                await _userManager.AddClaimAsync(entidad, new Claim("Nombres", entidad.Nombres));
                await _userManager.AddClaimAsync(entidad, new Claim("Foto", entidad.Foto));
                await _userManager.AddClaimAsync(entidad, new Claim(ClaimTypes.Role, usuario.Privilegio));
                await _userManager.AddClaimAsync(entidad, new Claim("Institucion", entidad.InstitucionId.ToString()));

                return RedirectToAction("Index");
            }
            else
            {
                var entidad = await _userManager.FindByIdAsync(usuario.Id);

                entidad.UserName = usuario.UserName;
                entidad.Email = usuario.Email;
                entidad.PhoneNumber = usuario.PhoneNumber;
                entidad.Nombres = usuario.Nombres;
                entidad.InstitucionId = await ConseguirInstitucionIdAsync();
                entidad.Estado = usuario.Estado;
                entidad.Privilegio = usuario.Privilegio;

                if (usuario.Foto != null)
                    entidad.Foto = usuario.Foto;

                await ActualizarClaim(entidad, "Nombres", entidad.Nombres);
                await ActualizarClaim(entidad, "Foto", entidad.Foto);
                await ActualizarClaim(entidad, ClaimTypes.Role, entidad.Privilegio);
                await ActualizarClaim(entidad, "Institucion", entidad.InstitucionId.ToString());

                var resultado = await _userManager.UpdateAsync(entidad);
                if (!resultado.Succeeded)
                {
                    foreach (var error in resultado.Errors)
                    {
                        ModelState.TryAddModelError(error.Code, error.Description);
                    }

                    return RedirectToAction("ErrorInterno", "Error",
                        new { nombreError = "No se pudo actualizar el usuario.", controlador = "Usuarios" });
                }

                return RedirectToAction("Index");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(string key)
        {
            var usuario = await _userManager.FindByIdAsync(key);

            var resultado = await _userManager.DeleteAsync(usuario);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }

                return RedirectToAction("ErrorInterno", "Error",
                        new { nombreError = "No se pudo eliminar el usuario.", controlador = "Usuarios" });
            }

            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> PerfilUsuario()
        {
            var usuario = await UsuarioAutentificado();

            return View(usuario);
        }

        [HttpGet]
        public IActionResult CambiarContrasenia()
        {
            var cambio = new CambioContraseniaViewModel();

            return View(cambio);
        }

        [HttpPost]
        public async Task<IActionResult> CambiarContrasenia(CambioContraseniaViewModel cambioDto)
        {
            if (!ModelState.IsValid)
            {
                return View(cambioDto);
            }

            var usuario = await UsuarioAutentificado();

            var resultado = await _userManager.ChangePasswordAsync(usuario, cambioDto.ContraseniaActual,
                cambioDto.NuevaContrasenia);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }

                return RedirectToAction("ErrorInterno", "Error",
                        new { nombreError = "No se pudo cambiar la contraseña del usuario.", controlador = "Usuarios" });
            }

            return RedirectToAction("Logout", "Autentificacion");
        }

        public async Task<IActionResult> ReiniciarContrasenia(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            var tokenReinicio = await _userManager.GeneratePasswordResetTokenAsync(usuario);
            var reinicioContrasenia = await _userManager.ResetPasswordAsync(usuario, tokenReinicio, usuario.UserName);

            usuario.PrimerAcceso = false;
            await _userManager.UpdateAsync(usuario);

            ViewBag.Usuario = usuario;

            return View();
        }

        [HttpGet]
        public IActionResult PrimerAcceso()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PrimerAcceso(string actualContrasenia, string nuevaContrasenia)
        {
            if (actualContrasenia == null || nuevaContrasenia == null)
                return View();
            
            var usuario = await UsuarioAutentificado();

            var resultado = await _userManager.ChangePasswordAsync(usuario, actualContrasenia, nuevaContrasenia);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }

                return RedirectToAction("ErrorInterno", "Error",
                        new { nombreError = "No se pudo cambiar la contraseña del usuario.", controlador = "Usuarios" });
            }

            usuario.PrimerAcceso = true;
            await _userManager.UpdateAsync(usuario);

            return RedirectToAction("Logout", "Autentificacion");
        }

        private async Task<Guid> ConseguirInstitucionIdAsync()
        {
            var institucion = await _dataCommon.GetInstitucionAsync();

            return institucion.Id;
        }

        private async Task<Usuario> UsuarioAutentificado()
        {
            var usuario = await _userManager.GetUserAsync(HttpContext.User);

            return usuario;
        }

        private async Task<IdentityResult> ActualizarClaim(Usuario usuario, string nombreClaim, string valorClaim)
        {
            var listaClaims = await _userManager.GetClaimsAsync(usuario);

            var claim = listaClaims.Where(x => x.Type == nombreClaim).FirstOrDefault();

            if (claim != null)
                await _userManager.RemoveClaimAsync(usuario, claim);

            var claimNuevo= new Claim(nombreClaim, valorClaim);

            return await _userManager.AddClaimAsync(usuario, claimNuevo);
        }
    }
}
