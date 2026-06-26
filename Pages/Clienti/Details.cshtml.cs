using System.Collections.Generic;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ImobERP.Pages.Clienti
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

        public Client Client { get; set; }
        public List<Factura> Facturi { get; set; } = new List<Factura>();
        public decimal SoldTotal { get; set; }
        public decimal RestanteTotal { get; set; }

        public IActionResult OnGet(int id)
        {
            Client = _context.Clienti
                .Include(c => c.Contracte)
                    .ThenInclude(contract => contract.Proprietate)
                .Include(c => c.Contracte)
                    .ThenInclude(contract => contract.Facturi)
                        .ThenInclude(factura => factura.Plati)
                .FirstOrDefault(c => c.Id == id);

            if (Client == null)
            {
                return RedirectToPage("Index");
            }

            if (Client.Contracte != null)
            {
                foreach (var contract in Client.Contracte)
                {
                    if (contract.Facturi != null)
                    {
                        foreach (var factura in contract.Facturi)
                        {
                            Facturi.Add(factura);
                            SoldTotal = SoldTotal + factura.Sold;

                            if (factura.EsteRestanta)
                            {
                                RestanteTotal = RestanteTotal + factura.Sold;
                            }
                        }
                    }
                }
            }

            return Page();
        }
    }
}
