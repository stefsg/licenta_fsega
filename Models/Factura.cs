using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImobERP.Models
{
    public class Factura
    {
        public int Id { get; set; }

        [Display(Name = "Numar factura")]
        public string NumarFactura { get; set; }

        [Display(Name = "Contract")]
        public int ContractId { get; set; }
        public Contract Contract { get; set; }

        [Display(Name = "Data emitere")]
        [DataType(DataType.Date)]
        public DateTime DataEmitere { get; set; }

        [Display(Name = "Data scadenta")]
        [DataType(DataType.Date)]
        public DateTime DataScadenta { get; set; }

        [Display(Name = "Perioada")]
        public string Perioada { get; set; }

        [Display(Name = "Suma")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Suma { get; set; }

        [Display(Name = "Baza impozabila")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999999, ErrorMessage = "Baza impozabila nu poate fi negativa.")]
        public decimal BazaImpozabila { get; set; }

        [Display(Name = "Cota TVA (%)")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal CotaTva { get; set; }

        [Display(Name = "Valoare TVA")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ValoareTva { get; set; }

        [Display(Name = "Total cu TVA")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCuTva { get; set; }

        public List<Plata> Plati { get; set; }

        [NotMapped]
        public decimal SumaAchitata
        {
            get
            {
                decimal total = 0;
                if (Plati != null)
                {
                    foreach (var plata in Plati)
                    {
                        total = total + plata.Suma;
                    }
                }
                return total;
            }
        }

        [NotMapped]
        public decimal Sold
        {
            get
            {
                return TotalCuTva - SumaAchitata;
            }
        }

        [NotMapped]
        public bool EsteRestanta
        {
            get
            {
                return Sold > 0 && DataScadenta < DateTime.Today;
            }
        }

        [NotMapped]
        public string Stare
        {
            get
            {
                if (Sold <= 0)
                {
                    return "Achitata";
                }
                if (EsteRestanta)
                {
                    return "Restanta";
                }
                return "Neachitata";
            }
        }
    }
}
