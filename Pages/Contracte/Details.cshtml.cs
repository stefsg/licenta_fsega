using System.IO;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ImobERP.Pages.Contracte
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DetailsModel(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public Contract Contract { get; set; }

        [BindProperty]
        public IFormFile FisierUpload { get; set; }

        public IActionResult OnGet(int id)
        {
            Contract = _context.Contracte
                .Include(c => c.Client)
                .Include(c => c.Proprietate)
                .FirstOrDefault(c => c.Id == id);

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

            if (FisierUpload != null)
            {
                string extensie = Path.GetExtension(FisierUpload.FileName).ToLower();
                if (extensie != ".pdf" || FisierUpload.ContentType != "application/pdf")
                {
                    TempData["Mesaj"] = "Fisierul trebuie sa fie in format PDF.";
                    return RedirectToPage("Details", new { id = id });
                }

                if (FisierUpload.Length > 5 * 1024 * 1024)
                {
                    TempData["Mesaj"] = "Fisierul depaseste limita de 5 MB.";
                    return RedirectToPage("Details", new { id = id });
                }

                string numeFisier = "contract_" + id + ".pdf";
                string folder = Path.Combine(_env.WebRootPath, "contracte");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string cale = Path.Combine(folder, numeFisier);
                using (var stream = new FileStream(cale, FileMode.Create))
                {
                    FisierUpload.CopyTo(stream);
                }

                Contract.FisierPdf = numeFisier;
                _context.SaveChanges();
            }

            TempData["Mesaj"] = "Fisierul PDF a fost incarcat.";
            return RedirectToPage("Details", new { id = id });
        }
    }
}
