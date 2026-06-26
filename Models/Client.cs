using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ImobERP.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nume")]
        public string Nume { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        public string Telefon { get; set; }

        [Display(Name = "Cod fiscal / CNP")]
        public string CodFiscal { get; set; }

        [Display(Name = "Adresa")]
        public string Adresa { get; set; }

        public List<Contract> Contracte { get; set; }
    }
}
