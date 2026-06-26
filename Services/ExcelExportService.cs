using System;
using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;

namespace ImobERP.Services
{
    public class ExcelExportService
    {
        private const string TipExcel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        public FileContentResult Exporta(string numeFisier, string numeFoaie, List<string> antet, List<List<object>> randuri)
        {
            XLWorkbook registru = new XLWorkbook();
            IXLWorksheet foaie = registru.Worksheets.Add(numeFoaie);

            for (int col = 0; col < antet.Count; col++)
            {
                IXLCell celula = foaie.Cell(1, col + 1);
                celula.Value = antet[col];
                celula.Style.Font.Bold = true;
            }

            for (int rand = 0; rand < randuri.Count; rand++)
            {
                List<object> valori = randuri[rand];
                for (int col = 0; col < valori.Count; col++)
                {
                    SeteazaValoare(foaie.Cell(rand + 2, col + 1), valori[col]);
                }
            }

            foaie.Columns().AdjustToContents();

            MemoryStream flux = new MemoryStream();
            registru.SaveAs(flux);
            byte[] octeti = flux.ToArray();

            return new FileContentResult(octeti, TipExcel)
            {
                FileDownloadName = numeFisier
            };
        }

        private void SeteazaValoare(IXLCell celula, object valoare)
        {
            if (valoare == null)
            {
                celula.Value = "";
            }
            else if (valoare is string text)
            {
                celula.Value = text;
            }
            else if (valoare is DateTime data)
            {
                celula.Value = data;
                celula.Style.DateFormat.Format = "dd.mm.yyyy";
            }
            else if (valoare is decimal numarZecimal)
            {
                celula.Value = (double)numarZecimal;
                celula.Style.NumberFormat.Format = "0.00";
            }
            else if (valoare is double numarReal)
            {
                celula.Value = numarReal;
            }
            else if (valoare is int numarIntreg)
            {
                celula.Value = numarIntreg;
            }
            else
            {
                celula.Value = valoare.ToString();
            }
        }
    }
}
