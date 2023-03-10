using ImageMagick;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.ManipulacionImagen
{
    public static class TamanioImagen
    {
        public static string TamanioFoto(string rutaFoto)
        {
            var ruta01 = @"C:\Proyectos\Proyectos Trabajo\Carnet\Codigo\Proyecto.Web\wwwroot\images\basecarnet\carnetFrente.png";
            var ruta02 = @"C:\Proyectos\Proyectos Trabajo\Carnet\Codigo\Proyecto.Web\wwwroot\images\carnets\4b6d1a2e-d28c-48f0-a24d-d4f47d7c9b6b_depositphotos_21568785-stock-photo-man-pointing.jpg";
            var ruta03 = @"C:\Proyectos\Proyectos Trabajo\Carnet\Codigo\Proyecto.Web\wwwroot\images\carnets\final.png";
            
            using (var imagen01 = new MagickImage(ruta01))
            {
                MagickImage imagen02 = new MagickImage(ruta02);
                var size = new MagickGeometry(130, 130);
                size.IgnoreAspectRatio = true;
                imagen02.Resize(size);
                imagen01.Composite(imagen02, 100, 124, CompositeOperator.Over);

                imagen01.Write(ruta03);
            }

            return rutaFoto;
        }
    }
}
