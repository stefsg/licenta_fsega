using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Contracte
{
    public class ReinnoireModel : PageModel
    {
        private readonly AppDbContext _context;

        public ReinnoireModel(AppDbContext context)
        {
            _context = context;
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

            if (Contract != null)
            {
                Contract.DataSfarsit = Contract.DataSfarsit.AddYears(1);
                Contract.Status = "Activ";
                _context.SaveChanges();
            }

            TempData["Mesaj"] = "Contractul a fost reinnoit.";
            return RedirectToPage("Index");
        }
    }
}
