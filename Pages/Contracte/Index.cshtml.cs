using System.Collections.Generic;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ImobERP.Services;

namespace ImobERP.Pages.Contracte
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

        public List<Contract> Contracte { get; set; }

        public void OnGet()
        {
            Contracte = _context.Contracte
                .Include(c => c.Client)
                .Include(c => c.Proprietate)
                .ToList();
        }

        public IActionResult OnGetExport()
        {
            List<Contract> contracte = _context.Contracte
                .Include(c => c.Client)
                .Include(c => c.Proprietate)
                .ToList();

            List<string> antet = new List<string> { "Client", "Proprietate", "DataStart", "DataSfarsit" };
            List<List<object>> randuri = new List<List<object>>();
            foreach (var c in contracte)
            {
                randuri.Add(new List<object> { c.Client.Nume, c.Proprietate.Cod + " - " + c.Proprietate.Denumire, c.DataInceput, c.DataSfarsit });
            }

            return _excel.Exporta("Contracte.xlsx", "Contracte", antet, randuri);
        }
    }
}
