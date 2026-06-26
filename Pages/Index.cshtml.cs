using System;
using System.Collections.Generic;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ImobERP.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public int NumarClienti { get; set; }
        public int NumarProprietati { get; set; }
        public int ProprietatiLibere { get; set; }
        public int ProprietatiInchiriate { get; set; }
        public int ProprietatiMentenanta { get; set; }
        public decimal TotalFacturat { get; set; }
        public decimal TotalIncasat { get; set; }
        public decimal Sold { get; set; }
        public decimal Restante { get; set; }
        public List<Contract> ContracteExpira { get; set; } = new List<Contract>();

        public int ProcentIncasat { get; set; }
        public int RataOcupare { get; set; }
        public string StareFinanciara { get; set; }
        public int NumarFacturiRestante { get; set; }
        public int ContracteActive { get; set; }
        public List<Factura> FacturiRestante { get; set; } = new List<Factura>();
        public List<AuditLog> UltimeleActivitati { get; set; } = new List<AuditLog>();

        public void OnGet()
        {
            NumarClienti = _context.Clienti.Count();
            NumarProprietati = _context.Proprietati.Count();

            List<Proprietate> proprietati = _context.Proprietati.ToList();
            foreach (var proprietate in proprietati)
            {
                if (proprietate.Status == "Disponibila")
                {
                    ProprietatiLibere = ProprietatiLibere + 1;
                }
                if (proprietate.Status == "Inchiriata")
                {
                    ProprietatiInchiriate = ProprietatiInchiriate + 1;
                }
                if (proprietate.Status == "In mentenanta")
                {
                    ProprietatiMentenanta = ProprietatiMentenanta + 1;
                }
            }

            List<Factura> facturi = _context.Facturi
                .Include(f => f.Plati)
                .Include(f => f.Contract)
                    .ThenInclude(c => c.Client)
                .ToList();

            TotalFacturat = 0;
            TotalIncasat = 0;
            Restante = 0;

            foreach (var factura in facturi)
            {
                TotalFacturat = TotalFacturat + factura.TotalCuTva;
                TotalIncasat = TotalIncasat + factura.SumaAchitata;

                if (factura.EsteRestanta)
                {
                    Restante = Restante + factura.Sold;
                    FacturiRestante.Add(factura);
                }
            }

            Sold = TotalFacturat - TotalIncasat;
            FacturiRestante = FacturiRestante.OrderBy(f => f.DataScadenta).ToList();
            NumarFacturiRestante = FacturiRestante.Count;

            if (TotalFacturat > 0)
            {
                ProcentIncasat = (int)Math.Round(TotalIncasat / TotalFacturat * 100);
            }

            if (NumarProprietati > 0)
            {
                RataOcupare = (int)Math.Round((decimal)ProprietatiInchiriate / NumarProprietati * 100);
            }

            if (Restante == 0)
            {
                StareFinanciara = "Stabil";
            }
            else
            {
                StareFinanciara = "Atentie";
            }

            List<Contract> contracte = _context.Contracte
                .Include(c => c.Client)
                .Include(c => c.Proprietate)
                .ToList();

            foreach (var contract in contracte)
            {
                if (contract.Status == "Activ")
                {
                    ContracteActive = ContracteActive + 1;
                }

                if (contract.Status == "Activ"
                    && contract.DataSfarsit >= DateTime.Today
                    && contract.DataSfarsit <= DateTime.Today.AddDays(30))
                {
                    ContracteExpira.Add(contract);
                }
            }

            UltimeleActivitati = _context.AuditLogs
                .OrderByDescending(a => a.DataActiune)
                .Take(10)
                .ToList();
        }
    }
}
