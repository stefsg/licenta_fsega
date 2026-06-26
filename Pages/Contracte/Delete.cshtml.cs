using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Contracte
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly AuditService _audit;

        public DeleteModel(AppDbContext context, AuditService audit)
        {
            _context = context;
            _audit = audit;
        }

        [BindProperty]
        public Contract Contract { get; set; }

        public IActionResult OnGet(int id)
        {
            Contract = _context.Contracte.Find(id);

            if (Contract == null)
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            Contract = _context.Contracte.Find(id);

            if (Contract == null)
            {
                return RedirectToPage("Index");
            }

            if (_context.Facturi.Any(f => f.ContractId == id))
            {
                TempData["Mesaj"] = "Elementul nu poate fi sters deoarece are inregistrari asociate.";
                return RedirectToPage("Index");
            }

            _context.Contracte.Remove(Contract);
            _context.SaveChanges();

            _audit.Inregistreaza("Stergere", "Contract", id);

            TempData["Mesaj"] = "Inregistrarea a fost stearsa.";
            return RedirectToPage("Index");
        }
    }
}
