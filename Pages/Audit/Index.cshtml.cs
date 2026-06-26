using System.Collections.Generic;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ImobERP.Pages.Audit
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<AuditLog> Activitati { get; set; }

        public void OnGet()
        {
            Activitati = _context.AuditLogs
                .OrderByDescending(a => a.DataActiune)
                .ToList();
        }
    }
}
