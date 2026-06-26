using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImobERP.Models
{
    public class Contract
    {
        public int Id { get; set; }

        [Display(Name = "Numar contract")]
        public string NumarContract { get; set; }

        [Display(Name = "Client")]
        public int ClientId { get; set; }
        public Client Client { get; set; }

        [Display(Name = "Proprietate")]
        public int ProprietateId { get; set; }
        public Proprietate Proprietate { get; set; }

        [Display(Name = "Data inceput")]
        [DataType(DataType.Date)]
        public DateTime DataInceput { get; set; }

        [Display(Name = "Data sfarsit")]
        [DataType(DataType.Date)]
        public DateTime DataSfarsit { get; set; }

        [Display(Name = "Chirie lunara")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ChirieLunara { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Fisier PDF")]
        public string FisierPdf { get; set; }

        public List<Factura> Facturi { get; set; }
    }
}
