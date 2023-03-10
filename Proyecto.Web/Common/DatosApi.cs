using Newtonsoft.Json;
using Proyecto.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto.Web.Common
{
    public static class DatosApi
    {
        public static string urlBase = "https://servicios.cesac.mil.do/AomApiPersona";
        
        private static string ObtenerUrlBase()
        {
            return "https://servicios.cesac.mil.do/AomApiPersona/login";
        }
        
        public static async Task<string> ObtenerToken()
        {
            var url = $"{urlBase}/login";

            var usuario = new UsuarioParaApiVM
            {
                username = "413eb6587c5fd8abaabdae757382310c",
                clave = "26bb7324493f5e9a95ad37f67975526b"
            };

            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(usuario), Encoding.UTF8,
                    "application/json");
                using (var response = await httpClient.PostAsync(url, content))
                {
                    string token = await response.Content.ReadAsStringAsync();

                    if (token.Contains("token"))
                    {
                        return token;
                    }
                    else
                    {
                        return "error";
                    }
                }
            }
        }

        public static async Task<List<EmpleadoVM>> ObtenerListaEmpleados()
        {
            var url = $"{urlBase}/empleados/generales";
            var accessToken = await ObtenerToken();

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                //string jsonString = await httpClient.GetStringAsync(url);

                //var res = JsonConvert.DeserializeObject<List<EmpleadoVM>>(jsonString).ToList();

                //return res;

                using (var response = await httpClient.GetAsync(url))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();

                    var resultado = JsonConvert.DeserializeObject<List<EmpleadoVM>>(apiResponse);

                    return resultado;
                }
            }
        }
    }
}
