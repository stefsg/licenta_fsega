using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Clienti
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

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Clienti.Update(Client);
            _context.SaveChanges();

            _audit.Inregistreaza("Modificare", "Client", Client.Id);

            TempData["Mesaj"] = "Datele au fost salvate.";
            return RedirectToPage("Index");
        }
    }
}
