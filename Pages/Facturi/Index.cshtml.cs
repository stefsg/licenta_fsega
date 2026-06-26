using System.Collections.Generic;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ImobERP.Services;

namespace ImobERP.Pages.Facturi
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly ExcelExportService _excel;

        public IndexModel(AppDbContext context, ExcelExportService excel)
        {
            _context = context;
            _excel = excel;
        }

        public List<Factura> Facturi { get; set; }
        public string Stare { get; set; }

        public void OnGet(string stare)
        {
            Stare = stare;

            List<Factura> lista = _context.Facturi
                .Include(f => f.Contract)
                    .ThenInclude(contract => contract.Client)
                .Include(f => f.Plati)
                .ToList();

            if (string.IsNullOrEmpty(stare))
            {
                Facturi = lista;
            }
            else
            {
                List<Factura> filtrate = new List<Factura>();
                foreach (var factura in lista)
                {
                    if (factura.Stare == stare)
                    {
                        filtrate.Add(factura);
                    }
                }
                Facturi = filtrate;
            }
        }

        public IActionResult OnGetExport()
        {
            List<Factura> facturi = _context.Facturi
                .Include(f => f.Contract)
                    .ThenInclude(contract => contract.Client)
                .ToList();

            List<string> antet = new List<string> { "Numar", "Client", "Baza impozabila", "Cota TVA", "Valoare TVA", "Total cu TVA", "DataEmitere", "DataScadenta" };
            List<List<object>> randuri = new List<List<object>>();
            foreach (var f in facturi)
            {
                randuri.Add(new List<object> { f.NumarFactura, f.Contract.Client.Nume, f.BazaImpozabila, f.CotaTva, f.ValoareTva, f.TotalCuTva, f.DataEmitere, f.DataScadenta });
            }

            return _excel.Exporta("Facturi.xlsx", "Facturi", antet, randuri);
        }
    }
}
