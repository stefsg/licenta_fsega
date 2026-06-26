using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImobERP.Models
{
    public class Proprietate
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Cod")]
        public string Cod { get; set; }

        [Required]
        [Display(Name = "Denumire")]
        public string Denumire { get; set; }

        [Display(Name = "Tip")]
        public string Tip { get; set; }

        [Display(Name = "Adresa")]
        public string Adresa { get; set; }

        [Display(Name = "Suprafata (mp)")]
        [Range(0, 1000000.0, ErrorMessage = "Suprafata nu poate fi negativa.")]
        public double Suprafata { get; set; }

        [Display(Name = "Numar camere")]
        public int NumarCamere { get; set; }

        [Display(Name = "Pret pe mp")]
        [Range(0, 1000000.0, ErrorMessage = "Pretul pe mp nu poate fi negativ.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PretPeMp { get; set; }

        [Display(Name = "Chirie lunara")]
        [Range(0, 1000000.0, ErrorMessage = "Chiria lunara nu poate fi negativa.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ChirieLunara { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        public List<Contract> Contracte { get; set; }
    }
}
