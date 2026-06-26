using System;

namespace ImobERP.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public DateTime DataActiune { get; set; }
        public string Utilizator { get; set; }
        public string Actiune { get; set; }
        public string Entitate { get; set; }
        public int EntitateId { get; set; }
    }
}
