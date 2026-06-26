using System.Collections.Generic;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ImobERP.Services;

namespace ImobERP.Pages.Rapoarte
{
    public class RaportClient
    {
        public string Nume { get; set; }
        public decimal TotalFacturat { get; set; }
        public decimal TotalIncasat { get; set; }
        public decimal Sold { get; set; }
    }

    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly ExcelExportService _excel;

        public IndexModel(AppDbContext context, ExcelExportService excel)
        {
            _context = context;
            _excel = excel;
        }

        public List<RaportClient> SoldPeClient { get; set; }
        public List<Factura> Restante { get; set; }
        public string Cauta { get; set; }
        public string Sort { get; set; }

        public void OnGet(string cauta, string sort)
        {
            Cauta = cauta;
            Sort = sort;
            SoldPeClient = ConstruiesteSoldPeClient(cauta, sort);
            Restante = ConstruiesteRestante();
        }

        public IActionResult OnGetExport(string cauta, string sort)
        {
            List<RaportClient> lista = ConstruiesteSoldPeClient(cauta, sort);

            List<string> antet = new List<string> { "Client", "Total facturat", "Total incasat", "Sold" };
            List<List<object>> randuri = new List<List<object>>();
            foreach (var rand in lista)
            {
                randuri.Add(new List<object> { rand.Nume, rand.TotalFacturat, rand.TotalIncasat, rand.Sold });
            }

            return _excel.Exporta("raport_sold_clienti.xlsx", "Sold pe client", antet, randuri);
        }

        public IActionResult OnGetExportRestante()
        {
            List<Factura> lista = ConstruiesteRestante();

            List<string> antet = new List<string> { "Factura", "Client", "Scadenta", "Cota TVA", "Valoare TVA", "Total cu TVA", "Sold" };
            List<List<object>> randuri = new List<List<object>>();
            foreach (var factura in lista)
            {
                randuri.Add(new List<object> { factura.NumarFactura, factura.Contract.Client.Nume, factura.DataScadenta, factura.CotaTva, factura.ValoareTva, factura.TotalCuTva, factura.Sold });
            }

            return _excel.Exporta("raport_restante.xlsx", "Restante", antet, randuri);
        }

        private List<RaportClient> ConstruiesteSoldPeClient(string cauta, string sort)
        {
            List<Client> clienti = _context.Clienti
                .Include(c => c.Contracte)
                    .ThenInclude(contract => contract.Facturi)
                        .ThenInclude(factura => factura.Plati)
                .ToList();

            List<RaportClient> lista = new List<RaportClient>();
            foreach (var client in clienti)
            {
                RaportClient rand = new RaportClient();
                rand.Nume = client.Nume;

                if (client.Contracte != null)
                {
                    foreach (var contract in client.Contracte)
                    {
                        if (contract.Facturi != null)
                        {
                            foreach (var factura in contract.Facturi)
                            {
                                rand.TotalFacturat = rand.TotalFacturat + factura.TotalCuTva;
                                rand.TotalIncasat = rand.TotalIncasat + factura.SumaAchitata;
                                rand.Sold = rand.Sold + factura.Sold;
                            }
                        }
                    }
                }

                lista.Add(rand);
            }

            if (!string.IsNullOrEmpty(cauta))
            {
                List<RaportClient> filtrate = new List<RaportClient>();
                foreach (var rand in lista)
                {
                    if (rand.Nume.ToLower().Contains(cauta.ToLower()))
                    {
                        filtrate.Add(rand);
                    }
                }
                lista = filtrate;
            }

            if (sort == "sold_desc")
            {
                lista = lista.OrderByDescending(r => r.Sold).ToList();
            }
            else if (sort == "sold_asc")
            {
                lista = lista.OrderBy(r => r.Sold).ToList();
            }
            else
            {
                lista = lista.OrderBy(r => r.Nume).ToList();
            }

            return lista;
        }

        private List<Factura> ConstruiesteRestante()
        {
            List<Factura> facturi = _context.Facturi
                .Include(f => f.Contract)
                    .ThenInclude(contract => contract.Client)
                .Include(f => f.Plati)
                .ToList();

            List<Factura> restante = new List<Factura>();
            foreach (var factura in facturi)
            {
                if (factura.EsteRestanta)
                {
                    restante.Add(factura);
                }
            }

            return restante;
        }
    }
}
