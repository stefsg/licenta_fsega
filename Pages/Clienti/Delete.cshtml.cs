using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Clienti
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
        public Client Client { get; set; }

        public IActionResult OnGet(int id)
        {
            Client = _context.Clienti.Find(id);

            if (Client == null)
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            Client = _context.Clienti.Find(id);

            if (Client == null)
            {
                return RedirectToPage("Index");
            }

            if (_context.Contracte.Any(c => c.ClientId == id))
            {
                TempData["Mesaj"] = "Elementul nu poate fi sters deoarece are inregistrari asociate.";
                return RedirectToPage("Index");
            }

            _context.Clienti.Remove(Client);
            _context.SaveChanges();

            _audit.Inregistreaza("Stergere", "Client", id);

            TempData["Mesaj"] = "Inregistrarea a fost stearsa.";
            return RedirectToPage("Index");
        }
    }
}
