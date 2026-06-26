using System.IO;
using System.Linq;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace ImobERP.Pages.Facturi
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

        public Factura Factura { get; set; }
        public bool PdfExista { get; set; }
        public string PdfNume { get; set; }
        public string PdfVersiune { get; set; }

        public IActionResult OnGet(int id)
        {
            Factura = _context.Facturi
                .Include(f => f.Contract)
                .Include(f => f.Plati)
                .FirstOrDefault(f => f.Id == id);

            if (Factura == null)
            {
                return RedirectToPage("Index");
            }

            PdfNume = "factura_" + id + ".pdf";
            string cale = Path.Combine(_env.WebRootPath, "facturi", PdfNume);

            if (System.IO.File.Exists(cale))
            {
                PdfExista = true;
                PdfVersiune = System.IO.File.GetLastWriteTime(cale).Ticks.ToString();
            }

            return Page();
        }

        public IActionResult OnPostGenereaza(int id)
        {
            Factura = _context.Facturi
                .Include(f => f.Contract)
                    .ThenInclude(c => c.Client)
                .Include(f => f.Contract)
                    .ThenInclude(c => c.Proprietate)
                .Include(f => f.Plati)
                .FirstOrDefault(f => f.Id == id);

            if (Factura == null)
            {
                return RedirectToPage("Index");
            }

            string folder = Path.Combine(_env.WebRootPath, "facturi");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string cale = Path.Combine(folder, "factura_" + id + ".pdf");

            Factura factura = Factura;

            byte[] logo = null;
            string caleLogo = Path.Combine(_env.WebRootPath, "img", "logo-bw.png");
            if (System.IO.File.Exists(caleLogo))
            {
                logo = System.IO.File.ReadAllBytes(caleLogo);
            }

            string descriere = "Chirie";
            if (!string.IsNullOrEmpty(factura.Perioada))
            {
                descriere = descriere + " " + factura.Perioada;
            }
            descriere = descriere + " - " + factura.Contract.Proprietate.Cod + " " + factura.Contract.Proprietate.Denumire;

            string codFiscalClient = string.IsNullOrEmpty(factura.Contract.Client.CodFiscal) ? "-" : factura.Contract.Client.CodFiscal;
            string adresaClient = string.IsNullOrEmpty(factura.Contract.Client.Adresa) ? "-" : factura.Contract.Client.Adresa;
            string perioada = string.IsNullOrEmpty(factura.Perioada) ? "-" : factura.Perioada;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Content().Column(col =>
                    {
                        col.Spacing(12);

                        col.Item().Row(row =>
                        {
                            if (logo != null)
                            {
                                row.ConstantItem(170).Image(logo);
                            }
                            else
                            {
                                row.ConstantItem(170).Text("ImobERP").FontSize(20).Bold();
                            }

                            row.RelativeItem().AlignRight().Column(c =>
                            {
                                c.Item().Text("FACTURA").FontSize(22).Bold();
                                c.Item().Text("Seria IMB  Nr. " + factura.NumarFactura);
                                c.Item().Text("Data emiterii: " + factura.DataEmitere.ToString("dd.MM.yyyy"));
                                c.Item().Text("Data scadentei: " + factura.DataScadenta.ToString("dd.MM.yyyy"));
                                c.Item().Text("Stare: " + factura.Stare);
                            });
                        });

                        col.Item().LineHorizontal(1);

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Spacing(2);
                                c.Item().Text("FURNIZOR").Bold();
                                c.Item().Text("ImobERP SRL");
                                c.Item().Text("CUI: RO00000000");
                                c.Item().Text("Reg. Com.: J00/000/2024");
                                c.Item().Text("Adresa: Str. Exemplu nr. 1, Bucuresti");
                                c.Item().Text("IBAN: RO00 BANK 0000 0000 0000 0000");
                                c.Item().Text("Banca: Banca Exemplu");
                            });

                            row.ConstantItem(20);

                            row.RelativeItem().Column(c =>
                            {
                                c.Spacing(2);
                                c.Item().Text("CUMPARATOR").Bold();
                                c.Item().Text(factura.Contract.Client.Nume);
                                c.Item().Text("CUI/CNP: " + codFiscalClient);
                                c.Item().Text("Adresa: " + adresaClient);
                            });
                        });

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(2);
                                columns.ConstantColumn(55);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("#e5e7eb").Border(0.5f).Padding(5).Text("Descriere").Bold();
                                header.Cell().Background("#e5e7eb").Border(0.5f).Padding(5).AlignRight().Text("Baza impozabila").Bold();
                                header.Cell().Background("#e5e7eb").Border(0.5f).Padding(5).AlignRight().Text("Cota TVA").Bold();
                                header.Cell().Background("#e5e7eb").Border(0.5f).Padding(5).AlignRight().Text("Valoare TVA").Bold();
                                header.Cell().Background("#e5e7eb").Border(0.5f).Padding(5).AlignRight().Text("Total cu TVA").Bold();
                            });

                            table.Cell().Border(0.5f).Padding(5).Text(descriere);
                            table.Cell().Border(0.5f).Padding(5).AlignRight().Text(factura.BazaImpozabila.ToString("0.00") + " lei");
                            table.Cell().Border(0.5f).Padding(5).AlignRight().Text(factura.CotaTva.ToString("0") + "%");
                            table.Cell().Border(0.5f).Padding(5).AlignRight().Text(factura.ValoareTva.ToString("0.00") + " lei");
                            table.Cell().Border(0.5f).Padding(5).AlignRight().Text(factura.TotalCuTva.ToString("0.00") + " lei");
                        });

                        col.Item().AlignRight().Column(t =>
                        {
                            t.Spacing(2);
                            t.Item().Text("Total baza impozabila: " + factura.BazaImpozabila.ToString("0.00") + " lei");
                            t.Item().Text("Total TVA (" + factura.CotaTva.ToString("0") + "%): " + factura.ValoareTva.ToString("0.00") + " lei");
                            t.Item().Text("Total de plata: " + factura.TotalCuTva.ToString("0.00") + " lei").FontSize(13).Bold();
                        });

                        col.Item().Column(c =>
                        {
                            c.Spacing(2);
                            c.Item().Text("Contract: " + factura.Contract.NumarContract);
                            c.Item().Text("Perioada facturata: " + perioada);
                            if (factura.CotaTva == 0)
                            {
                                c.Item().Text("Cota TVA 0% - neplatitor de TVA.");
                            }
                            c.Item().Text("Factura generata electronic, valabila fara semnatura si stampila.");
                        });
                    });

                    page.Footer().AlignCenter().Text("ImobERP - factura generata automat");
                });
            }).GeneratePdf(cale);

            TempData["Mesaj"] = "Factura PDF a fost generata.";
            return RedirectToPage("Details", new { id = id });
        }
    }
}
