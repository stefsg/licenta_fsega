using System;
using System.Collections.Generic;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ImobERP.Pages.Calendar
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Factura> FacturiScadente { get; set; } = new List<Factura>();
        public List<Contract> ContracteExpira { get; set; } = new List<Contract>();

        public void OnGet()
        {
            List<Factura> facturi = _context.Facturi
                .Include(f => f.Plati)
                .Include(f => f.Contract)
                    .ThenInclude(c => c.Client)
                .ToList();

            FacturiScadente = facturi
                .Where(f => f.Sold > 0)
                .OrderBy(f => f.DataScadenta)
                .ToList();

            ContracteExpira = _context.Contracte
                .Include(c => c.Client)
                .Include(c => c.Proprietate)
                .Where(c => c.Status == "Activ")
                .OrderBy(c => c.DataSfarsit)
                .ToList();
        }
    }
}
