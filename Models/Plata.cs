using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImobERP.Models
{
    public class Plata
    {
        public int Id { get; set; }

        [Display(Name = "Factura")]
        public int FacturaId { get; set; }
        public Factura Factura { get; set; }

        [Display(Name = "Data plata")]
        [DataType(DataType.Date)]
        public DateTime DataPlata { get; set; }

        [Display(Name = "Suma")]
        [Range(0, 1000000000.0, ErrorMessage = "Plata nu poate fi negativa.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Suma { get; set; }

        [Display(Name = "Metoda")]
        public string Metoda { get; set; }
    }
}
