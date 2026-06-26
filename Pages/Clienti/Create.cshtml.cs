using ImobERP.Data;
using ImobERP.Models;
using ImobERP.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Clienti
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
        public Client Client { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Clienti.Add(Client);
            _context.SaveChanges();

            _audit.Inregistreaza("Creare", "Client", Client.Id);

            TempData["Mesaj"] = "Datele au fost salvate.";
            return RedirectToPage("Index");
        }
    }
}
