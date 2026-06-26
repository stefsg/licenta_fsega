using System.Collections.Generic;
using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Contracte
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
        public Contract Contract { get; set; }

        public List<Client> Clienti { get; set; }
        public List<Proprietate> Proprietati { get; set; }

        public void OnGet()
        {
            Clienti = _context.Clienti.ToList();
            Proprietati = _context.Proprietati.ToList();
        }

        public IActionResult OnPost()
        {
            if (Contract.DataSfarsit < Contract.DataInceput)
            {
                ModelState.AddModelError("Contract.DataSfarsit", "Data sfarsit trebuie sa fie mai mare sau egala cu data inceput.");
            }

            if (!ModelState.IsValid)
            {
                Clienti = _context.Clienti.ToList();
                Proprietati = _context.Proprietati.ToList();
                return Page();
            }

            _context.Contracte.Add(Contract);
            _context.SaveChanges();

            _audit.Inregistreaza("Creare", "Contract", Contract.Id);

            TempData["Mesaj"] = "Datele au fost salvate.";
            return RedirectToPage("Index");
        }
    }
}
