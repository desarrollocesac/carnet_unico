using Microsoft.AspNetCore.Authentication;
using Newtonsoft.Json;
using Proyecto.Web.Data.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Proyecto.Web.Extensions
{
    public class ClaimPersonalizados : IClaimsTransformation
    {
        private readonly HttpClient _httpClient;
        public ClaimPersonalizados()
        {
            _httpClient = new HttpClient();
        }

        public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {
            var clone = principal.Clone();
            var identity = (ClaimsIdentity)clone.Identity;

            var usuarioClaim = principal.FindFirst(ClaimTypes.NameIdentifier);

            if (usuarioClaim == null)
                return clone;

            var usuarioId = usuarioClaim.Value;
            var appSiglas = "SCU";

            try
            {
                //var contenido = await _httpClient.GetStringAsync($"https://apipermisos.appcesac.com/api/Usuarios/ConseguirPermisosPorUsuarioIdConSiglasApp/{usuarioId}/{appSiglas}");
                var contenido = await _httpClient.GetStringAsync($"https://pga.cesac.mil.do/apiPermisosPga/api/Usuarios/ConseguirPermisosPorUsuarioIdConSiglasApp/{usuarioId}/{appSiglas}");

                var permisos = JsonConvert.DeserializeObject<List<PermisosDto>>(contenido);

                foreach (var rol in permisos.GroupBy(x => x.TipoPermiso))
                {
                    var primero = rol.First();

                    identity.AddClaim(new Claim(ClaimTypes.Role, primero.TipoPermiso));

                    foreach (var permiso in rol)
                    {
                        identity.AddClaim(new Claim("permiso", $"{permiso.ValorPermiso}"));
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error de HTTP al obtener permisos: {ex.Message}");
            }

            return clone;
        }
    }
}
