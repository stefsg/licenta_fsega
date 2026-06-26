using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Proprietati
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
        public Proprietate Proprietate { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Proprietate.ChirieLunara = (decimal)Proprietate.Suprafata * Proprietate.PretPeMp;

            _context.Proprietati.Add(Proprietate);
            _context.SaveChanges();

            _audit.Inregistreaza("Creare", "Proprietate", Proprietate.Id);

            TempData["Mesaj"] = "Datele au fost salvate.";
            return RedirectToPage("Index");
        }
    }
}
