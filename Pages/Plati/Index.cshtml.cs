using System.Collections.Generic;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ImobERP.Services;

namespace ImobERP.Pages.Plati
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

        public List<Plata> Plati { get; set; }

        public void OnGet()
        {
            Plati = _context.Plati
                .Include(p => p.Factura)
                .ToList();
        }

        public IActionResult OnGetExport()
        {
            List<Plata> plati = _context.Plati
                .Include(p => p.Factura)
                .ToList();

            List<string> antet = new List<string> { "Factura", "Suma", "DataPlata" };
            List<List<object>> randuri = new List<List<object>>();
            foreach (var p in plati)
            {
                randuri.Add(new List<object> { p.Factura.NumarFactura, p.Suma, p.DataPlata });
            }

            return _excel.Exporta("Plati.xlsx", "Plati", antet, randuri);
        }
    }
}
