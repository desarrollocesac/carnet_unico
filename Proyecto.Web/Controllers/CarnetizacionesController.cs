using AspNetCoreHero.ToastNotification.Abstractions;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Proyecto.Web.Common;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Entities;
using Proyecto.Web.ManipulacionImagen;
using Proyecto.Web.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.Controllers
{
    public class CarnetizacionesController : Controller
    {
        private readonly BaseContext _context;
        private readonly INotyfService _notyf;
        private readonly UploadFileCommon _upload;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public CarnetizacionesController(BaseContext context, INotyfService notyf,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _notyf = notyf;
            _upload = new UploadFileCommon(webHostEnvironment);

            _webHostEnvironment = webHostEnvironment;
        }

        [Authorize(Policy = "Ver_Carnet")]
        public IActionResult Index()
        {
            //var claims = User.Claims.Select(claim => new { claim.Type, claim.Value }).ToArray();

            //var token = await DatosApi.ObtenerToken();

            //var listaEmpleados = await DatosApi.ObtenerListaEmpleados();

            return View();
        }

        [Authorize(Policy = "Ver_Carnet")]
        public IActionResult Previsualizacion() => View();

        [Authorize(Policy = "Crear_Carnet")]
        public async Task<IActionResult> NuevoEditar(Guid id)
        {
            if (id == Guid.Empty)
            {
                var entidad = new Carnetizacion();
                ViewBag.IdCarnetizacion = "";
                return View(entidad);
            }
            else
            {
                var entidad = await _context.CarnetizacionSet.FindAsync(id);
                ViewBag.IdCarnetizacion = entidad.Id.ToString();
                return View(entidad);
            }
        }

        [Authorize(Policy = "Ver_Carnet")]
        public IActionResult Ver(Guid id)
        {
            var entidad = _context.CarnetizacionSet.SingleOrDefault(x => x.Id == id);

            TamanioImagen.TamanioFoto("ruta");

            return View();
        }

        // Selecionar fechas para los reportes de pdf

        [Authorize(Roles = "SCU_Carnets_Pdf")]
        public IActionResult SelecionarFechaReporte(string error = null)
        {
            ViewBag.Error = error;
            return View();
        }

        // Selecionar fechas para los reportes de excel
        [Authorize(Roles = "SCU_Lista_Excel")]
        public IActionResult SelecionarFechaReporteExcel() => View();

        [Authorize(Policy = "Ver_Carnet")]
        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.CarnetizacionSet.AsNoTracking()
                                    .Where(x => x.Eliminada == false).ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Editar_Carnet")]
        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var entidad = _context.CarnetizacionSet.First(x => x.Id == key);
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
                return BadRequest("El carnet no es válido.");

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            _notyf.Success("El carnet fue actualizado.");

            return Ok();
        }

        [Authorize(Policy = "Crear_Carnet")]
        [HttpPost]
        public async Task<IActionResult> Guardar(Carnetizacion entidad, IFormFile fotoEmpleado)
        {
            //var existeNombre = await _context.CarnetizacionSet
            //        .SingleOrDefaultAsync(x => x.EmpleadoId == entidad.EmpleadoId);
            //if (existeNombre != null)
            //    return RedirectToAction("ErrorExisteNombre");

            if (fotoEmpleado != null)
            {
                //var ruta = Path.Combine(_webHostEnvironment.WebRootPath, "carnet/imagenes");
                var ruta = "carnet/imagenes";
                entidad.RutaFoto = _upload.SubirFoto(fotoEmpleado, ruta);
            }

            if (entidad.Altura == null)
                entidad.Altura = 75;

            if (entidad.Ancho == null)
                entidad.Ancho = 133;

            if (entidad.Horizontal == null)
                entidad.Horizontal = -12;

            if (entidad.Vertical == null)
                entidad.Vertical = 0;

            if (entidad.Id == Guid.Empty)
            {
                //entidad.Codigo = await GenerarCodigo();

                await _context.CarnetizacionSet.AddAsync(entidad);
                //TamanioImagen.TamanioFoto("ruta");
            }
            else
            {
                _context.CarnetizacionSet.Update(entidad);
            }

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());

            return RedirectToAction("Index");
        }

        [Authorize(Policy = "Eliminar_Carnet")]
        [HttpDelete]
        public async Task Anular(Guid key)
        {
            var entidad = await _context.CarnetizacionSet.FirstAsync(x => x.Id == key);

            entidad.Estado = false;
            _context.Remove(entidad);

            await _context.SaveChangesAsync(ConseguirNombreUsuarioActual());
        }

        private async Task<int> GenerarCodigo()
        {
            var lista = await _context.CarnetizacionSet.OrderByDescending(x => x.Codigo).ToListAsync();
            if (lista.Any())
            {
                var ultimaEntidad = lista.FirstOrDefault();
                if (ultimaEntidad != null)
                {
                    if (ultimaEntidad.Codigo > 0)
                        return ultimaEntidad.Codigo + 1;
                    else
                        return 1;
                }
            }

            return 1;
        }

        [Authorize(Policy = "Ver_Carnet")]
        public IActionResult Imprimir(Guid id)
        {
            var carnetizacion = _context.CarnetizacionSet.Find(id);
            var empleado = _context.EmpleadoSet.Find(carnetizacion.EmpleadoId);
            var cargo = _context.CargoSet.Find(carnetizacion.CargoId);
            var institucion = _context.SociedadSet.Find(carnetizacion.SociedadId);

            var folderBase = Path.Combine(_webHostEnvironment.WebRootPath, "carnet/base");
            var folderFoto = Path.Combine(_webHostEnvironment.WebRootPath, "carnet/imagenes");
            var rutaFondoFrente = Path.Combine(folderBase, "frente05_b.jpg");
            var rutaFondoAtras = Path.Combine(folderBase, "atras06.jpg");
            var rutaFoto = Path.Combine(folderFoto, carnetizacion.RutaFoto);
            //var rutaFoto = Path.Combine(folderFoto, "usuario6.jpg");

            Rectangle rectangle3x5 = new Rectangle(153, 243);

            Document doc = new Document(rectangle3x5, 0, 0, 0, 0);
            MemoryStream ms = new MemoryStream();
            PdfWriter write = PdfWriter.GetInstance(doc, ms);
            doc.Open();

            Image fondo = Image.GetInstance(rutaFondoFrente);
            fondo.Alignment = Image.UNDERLYING;
            fondo.ScaleToFit(153, 243);

            Image foto = Image.GetInstance(rutaFoto);
            foto.ScaleAbsoluteWidth((float)carnetizacion.Ancho);
            foto.ScaleAbsoluteHeight((float)carnetizacion.Altura);
            foto.SetAbsolutePosition(31, 131);

            PdfContentByte content = write.DirectContent;
            PdfTemplate temp = content.CreateTemplate(180, 101);
            temp.Ellipse(0, 0, 90, 90);
            temp.Clip();
            temp.NewPath();
            temp.AddImage(foto, (float)carnetizacion.Ancho, 0, 0, (float)carnetizacion.Altura,
                (float)carnetizacion.Horizontal, (float)carnetizacion.Vertical);
            temp.AddImage(foto);

            Image clipped = Image.GetInstance(temp);
            clipped.SetAbsolutePosition(31, 131);

            PdfContentByte pcb = write.DirectContent;

            //PdfPTable nombreCargo = new PdfPTable(2);
            //nombreCargo.TotalWidth = 140;
            //nombreCargo.DefaultCell.Border = Rectangle.NO_BORDER;
            //nombreCargo.DefaultCell.Padding = 0;

            Font fuenteNombre = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.Black);
            Font fuenteInstitucion = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.Black);
            Font fuenteCargo = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.Black);

            Font fuenteCedula = FontFactory.GetFont(FontFactory.HELVETICA, 5, BaseColor.Black);

            var nombre = empleado.Nombre.Length > 14 ? empleado.Nombre.Substring(0, 14).ToUpper() : empleado.Nombre.ToUpper();
            var apellido = empleado.Apellido.Length > 14 ? empleado.Apellido.Substring(0, 14).ToUpper() : empleado.Apellido.ToUpper();
            var nombreCargo = cargo.Nombre.Length > 13 ? cargo.Nombre.Substring(0, 13).ToUpper() : cargo.Nombre.ToUpper();
            var nombreInstitucion = institucion.Nombre.Length > 14 ? institucion.Nombre.Substring(0, 14).ToUpper() : institucion.Nombre.ToUpper();

            PdfContentByte cb = write.DirectContent;
            cb.BeginText();
            cb.SetTextMatrix(5, 110);
            cb.SetFontAndSize(fuenteNombre.BaseFont, 8.5f);
            cb.ShowText($"{nombre}");
            cb.EndText();

            cb.BeginText();
            cb.SetTextMatrix(5, 98);
            cb.SetFontAndSize(fuenteNombre.BaseFont, 8.5f);
            cb.ShowText($"{apellido}");
            cb.EndText();

            cb.BeginText();
            cb.SetTextMatrix(80, 110);
            cb.SetFontAndSize(fuenteCargo.BaseFont, 8.5f);
            cb.ShowText($"{nombreCargo}");
            cb.EndText();

            cb.BeginText();
            cb.SetTextMatrix(80, 98);
            cb.SetFontAndSize(fuenteInstitucion.BaseFont, 8.5f);
            cb.ShowText($"{nombreInstitucion}");
            cb.EndText();

            ////Primera Columna
            //nombreCargo.AddCell(new Paragraph($"{empleado.Nombre}", fuenteNombre));
            //nombreCargo.AddCell(new Paragraph($" {cargo.Nombre}", fuenteCargo));

            ////Segunda Columna
            //nombreCargo.AddCell(new Paragraph($"{empleado.Apellido}", fuenteNombre));
            //nombreCargo.AddCell(new Paragraph($" {institucion.Nombre}", fuenteInstitucion));

            //PdfPCell celda = new PdfPCell();
            //celda.PaddingLeft = 2;
            //celda.PaddingTop = 0;
            //celda.BorderWidth = 0;
            //celda.BorderColor = BaseColor.White;
            //celda.AddElement(new Paragraph($"{institucion.Nombre}", fuenteInstitucion));

            //nombreCargo.AddCell(celda);

            //nombreCargo.AddCell(new Paragraph($" {institucion.Nombre}", fuenteInstitucion));

            //nombreCargo.WriteSelectedRows(0, -1, 5, 125, pcb);

            PdfPTable fechaVencimiento = new PdfPTable(1);
            fechaVencimiento.TotalWidth = 143;
            fechaVencimiento.DefaultCell.Border = Rectangle.NO_BORDER;
            fechaVencimiento.DefaultCell.Padding = 0;

            Font fuenteVencimiento = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.White);

            fechaVencimiento.AddCell(new Paragraph($"Vence: {carnetizacion.Expiracion.ToString("dd/MM/yyyy")} No. {carnetizacion.Codigo}",
                fuenteVencimiento));

            fechaVencimiento.WriteSelectedRows(0, -1, 30, 59, pcb);

            Font fuenteEspacio = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9, BaseColor.White);

            Paragraph espacio = new Paragraph("_", fuenteEspacio);

            Paragraph cedula = new Paragraph($"CED: {empleado.Cedula}");
            cedula.Alignment = Element.ALIGN_CENTER;
            //cedula.Font = fuenteCedula;
            cedula.SetLeading(1.0f, 2.6f);


            Image fondoAtras = Image.GetInstance(rutaFondoAtras);
            fondoAtras.Alignment = Image.UNDERLYING;
            fondoAtras.ScaleToFit(153, 243);
            fondoAtras.Rotate();

            //PdfPTable cedula = new PdfPTable(1);
            //cedula.TotalWidth = 143;
            //cedula.DefaultCell.Border = Rectangle.NO_BORDER;
            //cedula.DefaultCell.Padding = 0;

            //cedula.AddCell("CED: 001-0000000-0");

            //PdfContentByte pcb2 = write.DirectContent;

            //cedula.WriteSelectedRows(0, -1, 5, 50, pcb2);



            doc.Add(fondo);
            //doc.Add(new Phrase("Hola Mundo"));
            //doc.Add(foto);
            doc.Add(clipped);
            //doc.Add(tabla);
            doc.NewPage();
            doc.SetMargins(0f, 0f, 40, 0f);
            doc.Add(fondoAtras);
            //doc.Add(new Paragraph("."));
            doc.Add(espacio);
            doc.Add(cedula);
            write.Close();
            doc.Close();

            return File(ms.ToArray(), "application/pdf");
        }

        [Authorize(Roles = "SCU_Carnets_Pdf")]
        public IActionResult GenerarReporteCarnet(DateTime desdeFecha, DateTime hastaFecha, bool estado)
        {
            //https://localhost:44394/Carnetizaciones/GenerarReporteCarnet
            var carnets = new List<Carnetizacion>();
            if (estado)
            {
                carnets = _context.CarnetizacionSet
                .Where(x => x.FechaCreacion >= desdeFecha && x.FechaCreacion <= hastaFecha && x.Eliminada == false && x.Estado).ToList();
            }
            else if (estado == false)
            {
                carnets = _context.CarnetizacionSet
                .Where(x => x.Eliminada == false && x.Estado == false).ToList();
            }

            var empleados = _context.EmpleadoSet.ToList();
            var cargos = _context.CargoSet.ToList();
            var instituciones = _context.SociedadSet.ToList();

            if (!carnets.Any())
            {
                return RedirectToAction("SelecionarFechaReporte", new { error = "No hay carnet." });
            }

            var carnetCambiar = carnets.First();

            var folderBase = Path.Combine(_webHostEnvironment.WebRootPath, "carnet/base");
            var folderFoto = Path.Combine(_webHostEnvironment.WebRootPath, "carnet/imagenes");
            var rutaFondoFrente = Path.Combine(folderBase, "frente05_b.jpg");
            var rutaFondoAtras = Path.Combine(folderBase, "atras06.jpg");
            //var rutaFoto = Path.Combine(folderFoto, carnetCambiar.RutaFoto);

            Document doc = new Document(PageSize.A4);
            MemoryStream ms = new MemoryStream();
            PdfWriter write = PdfWriter.GetInstance(doc, ms);
            doc.Open();

            PdfPTable tabla = new PdfPTable(3);

            var cantidadSinFoto = 0;

            var ejeXFrente = 34f;
            var ejeYFrente = 568f;

            var ejeXFoto = 65.5f;
            var ejeYFoto = 696f;

            var cantidadEjeY = 0;

            var ejeXNombre = 38f;
            var ejeYNombre = 675f;

            var ejeXApellido = 38f;
            var ejeYApellido = 662f;

            var ejeXCargo = 116f;
            var ejeYCargo = 675f;

            var ejeXInst = 116f;
            var ejeYInst = 662f;

            var ejeXCodigo = 60f;
            var ejeYCodigo = 622f;



            foreach (var car in carnets.OrderBy(x => x.Codigo))
            {
                if (car.RutaFoto != null)
                {
                    var ruta = Path.Combine(folderFoto, car.RutaFoto);

                    var frente = Image.GetInstance(rutaFondoFrente);
                    frente.ScaleAbsoluteWidth(153);
                    frente.ScaleAbsoluteHeight(243);
                    frente.SetAbsolutePosition(ejeXFrente, ejeYFrente);  // Se mueve el fondo

                    Image foto = Image.GetInstance(ruta);
                    foto.ScaleAbsoluteWidth(133);
                    foto.ScaleAbsoluteHeight(75);
                    foto.SetAbsolutePosition(31, 131);

                    PdfContentByte content = write.DirectContent;
                    PdfTemplate temp = content.CreateTemplate(180, 101);
                    temp.Ellipse(0, 0, 90, 90);
                    temp.Clip();
                    temp.NewPath();
                    temp.AddImage(foto, 133, 0, 0, 75, -20, 0);
                    temp.AddImage(foto);

                    Image clipped = Image.GetInstance(temp);
                    clipped.SetAbsolutePosition(ejeXFoto, ejeYFoto); //Se mueve la imagen

                    PdfContentByte contFrente = write.DirectContent;
                    contFrente.AddImage(frente);

                    contFrente.AddImage(clipped);

                    PdfContentByte pcb = write.DirectContent;

                    Font fuenteNombre = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.Black);
                    Font fuenteInstitucion = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.Black);
                    Font fuenteCargo = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.Black);

                    Font fuenteCedula = FontFactory.GetFont(FontFactory.HELVETICA, 5, BaseColor.Black);

                    var empleadoCambiar = empleados.First(x => x.Id == car.EmpleadoId);
                    var cargoCambiar = cargos.First(x => x.Id == car.CargoId);
                    var institucionCambiar = instituciones.First(x => x.Id == car.SociedadId);

                    var nombre = empleadoCambiar.Nombre.Length > 14 ? empleadoCambiar.Nombre.Substring(0, 14).ToUpper() : empleadoCambiar.Nombre.ToUpper();
                    var apellido = empleadoCambiar.Apellido.Length > 14 ? empleadoCambiar.Apellido.Substring(0, 14).ToUpper() : empleadoCambiar.Apellido.ToUpper();
                    var nombreCargo = cargoCambiar.Nombre.Length > 13 ? cargoCambiar.Nombre.Substring(0, 13).ToUpper() : cargoCambiar.Nombre.ToUpper();
                    var nombreInstitucion = institucionCambiar.Nombre.Length > 14 ? institucionCambiar.Nombre.Substring(0, 14).ToUpper() : institucionCambiar.Nombre.ToUpper();

                    PdfContentByte cb = write.DirectContent;
                    cb.BeginText();
                    cb.SetTextMatrix(ejeXNombre, ejeYNombre); // Se mueve el nombre
                    cb.SetFontAndSize(fuenteNombre.BaseFont, 8.5f);
                    cb.ShowText($"{nombre}");
                    cb.EndText();

                    cb.BeginText();
                    cb.SetTextMatrix(ejeXApellido, ejeYApellido);  //Se mueve el apellido
                    cb.SetFontAndSize(fuenteNombre.BaseFont, 8.5f);
                    cb.ShowText($"{apellido}");
                    cb.EndText();

                    cb.BeginText();
                    cb.SetTextMatrix(ejeXCargo, ejeYCargo);     //Se mueve cargo
                    cb.SetFontAndSize(fuenteCargo.BaseFont, 8.5f);
                    cb.ShowText($"{nombreCargo}");
                    cb.EndText();

                    cb.BeginText();
                    cb.SetTextMatrix(ejeXInst, ejeYInst); //Se mueve Institucion
                    cb.SetFontAndSize(fuenteInstitucion.BaseFont, 8.5f);
                    cb.ShowText($"{nombreInstitucion}");
                    cb.EndText();

                    PdfPTable fechaVencimiento = new PdfPTable(1);
                    fechaVencimiento.TotalWidth = 143;
                    fechaVencimiento.DefaultCell.Border = Rectangle.NO_BORDER;
                    fechaVencimiento.DefaultCell.Padding = 0;

                    Font fuenteVencimiento = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.White);

                    fechaVencimiento.AddCell(new Paragraph($"Vence: {car.Expiracion.ToString("dd/MM/yyyy")} No. {car.Codigo}",
                        fuenteVencimiento));

                    fechaVencimiento.WriteSelectedRows(0, -1, ejeXCodigo, ejeYCodigo, pcb);

                    if (ejeXFrente == 34f)
                    {
                        ejeXFrente = 221f;
                        ejeXFoto = 254f;
                        ejeXNombre = 226f;
                        ejeXApellido = 226f;
                        ejeXCargo = 302.5f;
                        ejeXInst = 302.5f;
                        ejeXCodigo = 247f;
                    }
                    else if (ejeXFrente == 221f)
                    {
                        ejeXFrente = 408f;
                        ejeXFoto = 441f;
                        ejeXNombre = 413f;
                        ejeXApellido = 413f;
                        ejeXCargo = 489f;
                        ejeXInst = 489f;
                        ejeXCodigo = 432f;
                    }
                    else if (ejeXFrente == 408f)
                    {
                        if (ejeYFrente == 568f)
                        {
                            ejeYFrente = 330f;
                            ejeYFoto = 458f;
                            ejeYNombre = 435f;
                            ejeYApellido = 422f;
                            ejeYCargo = 435f;
                            ejeYInst = 422f;
                            ejeYCodigo = 384f;

                            cantidadEjeY++;
                        }
                        else if (ejeYFrente == 330f)
                        {
                            ejeYFrente = 90f;
                            ejeYFoto = 218f;
                            ejeYNombre = 195f;
                            ejeYApellido = 182f;
                            ejeYCargo = 195f;
                            ejeYInst = 182f;
                            ejeYCodigo = 143f;

                            cantidadEjeY++;
                        }
                        else if (ejeYFrente == 90f)
                        {
                            ejeYFrente = 568f;
                            ejeYFoto = 696f;
                            ejeYNombre = 675f;
                            ejeYApellido = 662f;
                            ejeYCargo = 675f;
                            ejeYInst = 662f;
                            ejeYCodigo = 622f;

                            cantidadEjeY++;
                        }

                        ejeXFrente = 34f;
                        ejeXFoto = 65.5f;
                        ejeXNombre = 38f;
                        ejeXApellido = 38f;
                        ejeXCargo = 116f;
                        ejeXInst = 116f;
                        ejeXCodigo = 60f;
                    }

                    if (cantidadEjeY == 3)
                    {
                        doc.NewPage();
                        cantidadEjeY = 0;
                    }

                }
                else
                {
                    cantidadSinFoto++;
                }
            }

            write.Close();
            doc.Close();

            return File(ms.ToArray(), "application/pdf");
        }

        private string ConseguirNombreUsuarioActual() => HttpContext.User.Identity.Name;

        public async Task Importacion()
        {
            var lista = await _context.ExcelCarnetViejoSet.ToListAsync();

            foreach (var lis in lista)
            {
                //var empleado = new Empleado
                //{
                //    Nombre = lis.Nombre,
                //    Apellido = lis.Apellido,
                //    Cedula = "000-0000000-0",
                //    Estado = true
                //};

                //await _context.EmpleadoSet.AddAsync(empleado);

                //var existeCargo = _context.CargoSet.FirstOrDefault(x => x.Nombre == lis.Cargo);
                //if (existeCargo == null)
                //{
                //    var cargo = new Cargo
                //    {
                //        Nombre = lis.Cargo,
                //        Estado = true
                //    };

                //    await _context.CargoSet.AddAsync(cargo);
                //}

                //var existeInstitucion = _context.SociedadSet.FirstOrDefault(x => x.Nombre == lis.Institucion);
                //if (existeInstitucion == null)
                //{
                //    var instucion = new Sociedad
                //    {
                //        Nombre = lis.Institucion,
                //        Estado = true
                //    };

                //    await _context.SociedadSet.AddAsync(instucion);

                //    await _context.SaveChangesAsync();
                //}


            }



            foreach (var lis in lista)
            {
                var empleado = await _context.EmpleadoSet.FirstOrDefaultAsync(x => x.Nombre == lis.Nombre
                    && x.Apellido == lis.Apellido);

                var cargo = await _context.CargoSet.FirstOrDefaultAsync(x => x.Nombre == lis.Cargo);

                var institucion = await _context.SociedadSet.FirstOrDefaultAsync(x => x.Nombre == lis.Institucion);

                var carnetizacion = new Carnetizacion
                {
                    Codigo = lis.Numero,
                    Expiracion = lis.Fecha != null ? Convert.ToDateTime(lis.Fecha) : DateTime.Today.AddYears(-20),
                    Estado = true,
                    EmpleadoId = empleado.Id,
                    CargoId = cargo.Id,
                    SociedadId = institucion.Id
                };

                await _context.CarnetizacionSet.AddAsync(carnetizacion);
            }

            await _context.SaveChangesAsync();
        }

        [Authorize(Roles = "SCU_Lista_Excel")]
        public async Task<IActionResult> ReporteCarnetExcel(DateTime desdeFecha, DateTime hastaFecha)
        {
            var listaCarnets = await _context.CarnetizacionSet
                .Include(x => x.Empleado).Include(x => x.Cargo)
                .Include(x => x.Sociedad).AsNoTracking()
                .Where(x => x.FechaCreacion >= desdeFecha && x.FechaCreacion <= hastaFecha &&
                    x.Eliminada == false).OrderBy(x => x.Codigo)
                .ToListAsync();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var excel = new ExcelPackage())
            {
                var metodosReporte = new ReportesExcel();

                var hoja = metodosReporte.CrearHoja(excel, "Reporte Carnets");

                hoja.Column(1).Width = 10; //Codigo
                hoja.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                hoja.Column(2).Width = 40; //Nombre
                hoja.Column(3).Width = 25; //Cargo
                hoja.Column(3).Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                hoja.Column(4).Width = 15; //Institucion
                hoja.Column(5).Width = 15; //Expiracion
                hoja.Column(6).Width = 15; //Fecha 
                hoja.Column(7).Width = 25; //Tiene Foto?

                var titulo = hoja.Cells["A1"];
                titulo.Value = "REPORTE LISTA DE CARNETS";
                titulo.Style.Font.Size = 18;
                titulo.Style.Font.Bold = true;
                metodosReporte.CombinarCelda(hoja, 1, 1, 1, 7);
                titulo.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                var headerColum1 = hoja.Cells[3, 1];
                headerColum1.Value = "Codigo";
                headerColum1.Style.Font.Bold = true;
                headerColum1.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                var headerColum2 = hoja.Cells[3, 2];
                headerColum2.Value = "Nombre";
                headerColum2.Style.Font.Bold = true;
                headerColum2.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                var headerColum3 = hoja.Cells[3, 3];
                headerColum3.Value = "Cargo";
                headerColum3.Style.Font.Bold = true;
                headerColum3.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                var headerColum4 = hoja.Cells[3, 4];
                headerColum4.Value = "Institución";
                headerColum4.Style.Font.Bold = true;
                headerColum4.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                var headerColum5 = hoja.Cells[3, 5];
                headerColum5.Value = "Expiración";
                headerColum5.Style.Font.Bold = true;
                headerColum5.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                var headerColum6 = hoja.Cells[3, 6];
                headerColum6.Value = "Fecha";
                headerColum6.Style.Font.Bold = true;
                headerColum6.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                var headerColum7 = hoja.Cells[3, 7];
                headerColum7.Value = "¿Tiene Foto?";
                headerColum7.Style.Font.Bold = true;
                headerColum7.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                var fila = 4;

                foreach (var car in listaCarnets)
                {
                    hoja.Cells[fila, 1].Value = car.Codigo;
                    hoja.Cells[fila, 2].Value = car.Empleado.NombreCompleto;
                    hoja.Cells[fila, 3].Value = car.Cargo.Nombre;
                    hoja.Cells[fila, 4].Value = car.Sociedad.Nombre;
                    hoja.Cells[fila, 5].Value = car.Expiracion.ToString("dd/MM/yyyy");

                    var fecha = "Sin fecha registrada.";
                    if (car.FechaCreacion != null)
                    {
                        var fechaCrea = car.FechaCreacion.Value.DateTime;
                        fecha = fechaCrea.ToString("dd/MM/yyyy");
                    }

                    hoja.Cells[fila, 6].Value = fecha;

                    var tieneFoto = "No tiene foto registrada.";
                    if (car.RutaFoto != null)
                        tieneFoto = "Si tiene foto registrada.";

                    hoja.Cells[fila, 7].Value = tieneFoto;

                    fila++;
                }

                var excelData = excel.GetAsByteArray();

                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                var fileName = "ReporteCarnets.xlsx";
                return File(excelData, contentType, fileName);
            }
        }

    }
}
