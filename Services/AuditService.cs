using System;
using ImobERP.Data;
using ImobERP.Models;
using Microsoft.AspNetCore.Http;

namespace ImobERP.Services
{
    public class AuditService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _acces;

        public AuditService(AppDbContext context, IHttpContextAccessor acces)
        {
            _context = context;
            _acces = acces;
        }

        public void Inregistreaza(string actiune, string entitate, int entitateId)
        {
            string utilizator = "necunoscut";
            if (_acces.HttpContext != null
                && _acces.HttpContext.User != null
                && _acces.HttpContext.User.Identity != null
                && !string.IsNullOrEmpty(_acces.HttpContext.User.Identity.Name))
            {
                utilizator = _acces.HttpContext.User.Identity.Name;
            }

            AuditLog log = new AuditLog();
            log.DataActiune = DateTime.Now;
            log.Utilizator = utilizator;
            log.Actiune = actiune;
            log.Entitate = entitate;
            log.EntitateId = entitateId;

            _context.AuditLogs.Add(log);
            _context.SaveChanges();
        }
    }
}
