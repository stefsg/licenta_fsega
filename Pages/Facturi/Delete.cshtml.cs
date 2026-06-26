using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Facturi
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
        public Factura Factura { get; set; }

        public IActionResult OnGet(int id)
        {
            Factura = _context.Facturi.Find(id);

            if (Factura == null)
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            Factura = _context.Facturi.Find(id);

            if (Factura != null)
            {
                _context.Facturi.Remove(Factura);
                _context.SaveChanges();

                _audit.Inregistreaza("Stergere", "Factura", id);
            }

            TempData["Mesaj"] = "Inregistrarea a fost stearsa.";
            return RedirectToPage("Index");
        }
    }
}
