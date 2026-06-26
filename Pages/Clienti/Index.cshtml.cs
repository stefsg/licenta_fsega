using System.Collections.Generic;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ImobERP.Services;

namespace ImobERP.Pages.Clienti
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

        public List<Client> Clienti { get; set; }
        public string Cauta { get; set; }

        public void OnGet(string cauta)
        {
            Cauta = cauta;

            if (string.IsNullOrEmpty(cauta))
            {
                Clienti = _context.Clienti.ToList();
            }
            else
            {
                Clienti = _context.Clienti
                    .Where(c => c.Nume.ToLower().Contains(cauta.ToLower()))
                    .ToList();
            }
        }

        public IActionResult OnGetExport()
        {
            List<Client> clienti = _context.Clienti.ToList();

            List<string> antet = new List<string> { "Id", "Nume", "Telefon", "Email" };
            List<List<object>> randuri = new List<List<object>>();
            foreach (var client in clienti)
            {
                randuri.Add(new List<object> { client.Id, client.Nume, client.Telefon, client.Email });
            }

            return _excel.Exporta("Clienti.xlsx", "Clienti", antet, randuri);
        }
    }
}
