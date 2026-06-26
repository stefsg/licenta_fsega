using System;
using System.Collections.Generic;
using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ImobERP.Pages.Facturi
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
        public Factura Factura { get; set; }

        public List<Contract> Contracte { get; set; }

        public void OnGet()
        {
            Factura = new Factura();
            Factura.DataEmitere = DateTime.Today;
            Factura.DataScadenta = DateTime.Today;

            Contracte = _context.Contracte.Include(c => c.Client).ToList();
        }

        public IActionResult OnPost()
        {
            if (Factura.CotaTva != 0 && Factura.CotaTva != 19)
            {
                ModelState.AddModelError("Factura.CotaTva", "Cota TVA poate fi doar 0 sau 19.");
            }

            if (Factura.BazaImpozabila < 0)
            {
                ModelState.AddModelError("Factura.BazaImpozabila", "Baza impozabila nu poate fi negativa.");
            }

            if (Factura.DataScadenta < Factura.DataEmitere)
            {
                ModelState.AddModelError("Factura.DataScadenta", "Data scadenta trebuie sa fie mai mare sau egala cu data emiterii.");
            }

            if (!ModelState.IsValid)
            {
                Contracte = _context.Contracte.Include(c => c.Client).ToList();
                return Page();
            }

            Factura.ValoareTva = Factura.BazaImpozabila * Factura.CotaTva / 100;
            Factura.TotalCuTva = Factura.BazaImpozabila + Factura.ValoareTva;
            Factura.Suma = Factura.TotalCuTva;

            _context.Facturi.Add(Factura);
            _context.SaveChanges();

            _audit.Inregistreaza("Creare", "Factura", Factura.Id);

            TempData["Mesaj"] = "Datele au fost salvate.";
            return RedirectToPage("Index");
        }
    }
}
