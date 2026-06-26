using System.Collections.Generic;
using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Contracte
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly AuditService _audit;

        public EditModel(AppDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        [BindProperty]
        public Contract Contract { get; set; }

        public List<Client> Clienti { get; set; }
        public List<Proprietate> Proprietati { get; set; }

        public IActionResult OnGet(int id)
        {
            Contract = _context.Contracte.Find(id);

            if (Contract == null)
            {
                return RedirectToPage("Index");
            }

            Clienti = _context.Clienti.ToList();
            Proprietati = _context.Proprietati.ToList();

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Clienti = _context.Clienti.ToList();
                Proprietati = _context.Proprietati.ToList();
                return Page();
            }

            if (Contract.DataSfarsit < Contract.DataInceput)
            {
                ModelState.AddModelError("Contract.DataSfarsit", "Data sfarsit trebuie sa fie mai mare sau egala cu data inceput.");
                Clienti = _context.Clienti.ToList();
                Proprietati = _context.Proprietati.ToList();
                return Page();
            }

            Contract dinBaza = _context.Contracte.Find(Contract.Id);
            if (dinBaza == null)
            {
                return RedirectToPage("Index");
            }

            dinBaza.NumarContract = Contract.NumarContract;
            dinBaza.ClientId = Contract.ClientId;
            dinBaza.ProprietateId = Contract.ProprietateId;
            dinBaza.DataInceput = Contract.DataInceput;
            dinBaza.DataSfarsit = Contract.DataSfarsit;
            dinBaza.ChirieLunara = Contract.ChirieLunara;
            dinBaza.Status = Contract.Status;

            _context.SaveChanges();

            _audit.Inregistreaza("Modificare", "Contract", dinBaza.Id);

            TempData["Mesaj"] = "Datele au fost salvate.";
            return RedirectToPage("Index");
        }
    }
}
