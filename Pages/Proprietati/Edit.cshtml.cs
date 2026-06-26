using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Proprietati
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

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Proprietate.ChirieLunara = (decimal)Proprietate.Suprafata * Proprietate.PretPeMp;

            _context.Proprietati.Update(Proprietate);
            _context.SaveChanges();

            _audit.Inregistreaza("Modificare", "Proprietate", Proprietate.Id);

            TempData["Mesaj"] = "Datele au fost salvate.";
            return RedirectToPage("Index");
        }
    }
}
