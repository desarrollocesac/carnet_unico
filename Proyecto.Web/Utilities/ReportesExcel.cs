using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using System.Drawing;

namespace Proyecto.Web.Utilities
{
    public class ReportesExcel
    {
        public ExcelWorksheet CrearHoja(ExcelPackage p, string nombreHoja)
        {
            var ws = p.Workbook.Worksheets.Add(nombreHoja);
            //var ws = p.Workbook.Worksheets[1];
            ws.Name = nombreHoja;
            ws.Cells.Style.Font.Size = 11;
            ws.Cells.Style.Font.Name = "Calibri";
            //ws.Protection.IsProtected = true;
            //ws.Protection.SetPassword("123456");
            //ws.Protection.AllowSelectLockedCells = true;

            return ws;
        }

        public void AgregarImagen(ExcelWorksheet ws, int numFila, int numColumna, string filePath)
        {
            var img = Image.FromFile(filePath);

            ExcelPicture picture = null;

            if (img != null)
            {
                picture = ws.Drawings.AddPicture("imagen", img);
                picture.SetPosition(numFila, 0, numColumna, 0);
                //picture.From.Column = numColumna;
                //picture.From.Row = numFila;
                //picture.SetSize(100,100);
            }
        }

        public void CombinarCelda(ExcelWorksheet ws, int filaInicial, int columInicial,
            int filaFinal, int columFinal)
        {
            var combinar = ws.Cells[filaInicial, columInicial, filaFinal, columFinal];
            combinar.Merge = true;
            //combinar.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        }
    }
}
