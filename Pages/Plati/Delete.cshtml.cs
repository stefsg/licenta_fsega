using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Plati
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Plata Plata { get; set; }

        public IActionResult OnGet(int id)
        {
            Plata = _context.Plati.Find(id);

            if (Plata == null)
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            Plata = _context.Plati.Find(id);

            int facturaId = 0;
            if (Plata != null)
            {
                facturaId = Plata.FacturaId;
                _context.Plati.Remove(Plata);
                _context.SaveChanges();
            }

            TempData["Mesaj"] = "Plata a fost stearsa.";
            return RedirectToPage("/Facturi/Details", new { id = facturaId });
        }
    }
}
