using ImobERP.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ImobERP.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Client> Clienti { get; set; }
        public DbSet<Proprietate> Proprietati { get; set; }
        public DbSet<Contract> Contracte { get; set; }
        public DbSet<Factura> Facturi { get; set; }
        public DbSet<Plata> Plati { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
    }
}
