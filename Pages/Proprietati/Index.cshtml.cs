using System.Collections.Generic;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ImobERP.Services;

namespace ImobERP.Pages.Proprietati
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

        public List<Proprietate> Proprietati { get; set; }

        public void OnGet()
        {
            Proprietati = _context.Proprietati.ToList();
        }

        public IActionResult OnGetExport()
        {
            List<Proprietate> proprietati = _context.Proprietati.ToList();

            List<string> antet = new List<string> { "Cod", "Denumire", "Tip", "Suprafata", "PretPeMp", "ChirieLunara", "Status" };
            List<List<object>> randuri = new List<List<object>>();
            foreach (var p in proprietati)
            {
                randuri.Add(new List<object> { p.Cod, p.Denumire, p.Tip, p.Suprafata, p.PretPeMp, p.ChirieLunara, p.Status });
            }

            return _excel.Exporta("Proprietati.xlsx", "Proprietati", antet, randuri);
        }
    }
}
