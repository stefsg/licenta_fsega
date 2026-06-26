using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Proprietati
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
        public Proprietate Proprietate { get; set; }

        public IActionResult OnGet(int id)
        {
            Proprietate = _context.Proprietati.Find(id);

            if (Proprietate == null)
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            Proprietate = _context.Proprietati.Find(id);

            if (Proprietate == null)
            {
                return RedirectToPage("Index");
            }

            if (_context.Contracte.Any(c => c.ProprietateId == id))
            {
                TempData["Mesaj"] = "Elementul nu poate fi sters deoarece are inregistrari asociate.";
                return RedirectToPage("Index");
            }

            _context.Proprietati.Remove(Proprietate);
            _context.SaveChanges();

            _audit.Inregistreaza("Stergere", "Proprietate", id);

            TempData["Mesaj"] = "Inregistrarea a fost stearsa.";
            return RedirectToPage("Index");
        }
    }
}
