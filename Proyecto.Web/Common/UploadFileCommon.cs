using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;

namespace Proyecto.Web.Common
{
    public class UploadFileCommon
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public UploadFileCommon(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public string SubirFoto(IFormFile foto, string ruta)
        {
            string nombreUnico = null;

            if (foto != null)
            {
                string folder = Path.Combine(_webHostEnvironment.WebRootPath, ruta);
                nombreUnico = Guid.NewGuid().ToString() + "_" + foto.FileName;
                string rutaArchivo = Path.Combine(folder, nombreUnico);

                using (var fileStrem = new FileStream(rutaArchivo, FileMode.Create))
                {
                    foto.CopyTo(fileStrem);
                }
            }

            string resultado = null;

            if (nombreUnico != null)
            {
                //resultado = ruta + "/" + nombreUnico;
                resultado = nombreUnico;
            }

            return resultado;
        }
    }
}
