using System;
using System.Collections.Generic;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ImobERP.Pages.Plati
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly AuditService _audit;

        public CreateModel(AppDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        [BindProperty]
        public Plata Plata { get; set; }

        public List<Factura> Facturi { get; set; }

        public void OnGet(int facturaId)
        {
            Plata = new Plata();
            Plata.FacturaId = facturaId;
            Plata.DataPlata = DateTime.Today;

            Facturi = _context.Facturi.ToList();
        }

        public IActionResult OnPost()
        {
            if (Plata.Suma <= 0)
            {
                ModelState.AddModelError("Plata.Suma", "Suma trebuie sa fie mai mare decat zero.");
            }

            if (!ModelState.IsValid)
            {
                Facturi = _context.Facturi.ToList();
                return Page();
            }

            Factura factura = _context.Facturi
                .Include(f => f.Plati)
                .FirstOrDefault(f => f.Id == Plata.FacturaId);

            if (factura == null)
            {
                ModelState.AddModelError("", "Factura selectata nu a fost gasita.");
                Facturi = _context.Facturi.ToList();
                return Page();
            }

            decimal totalPlatit = factura.SumaAchitata + Plata.Suma;

            if (totalPlatit > factura.TotalCuTva)
            {
                ModelState.AddModelError("", "Plata depaseste valoarea facturii.");
                Facturi = _context.Facturi.ToList();
                return Page();
            }

            _context.Plati.Add(Plata);
            _context.SaveChanges();

            _audit.Inregistreaza("Creare", "Plata", Plata.Id);

            TempData["Mesaj"] = "Plata a fost inregistrata.";
            return RedirectToPage("/Facturi/Details", new { id = Plata.FacturaId });
        }
    }
}
