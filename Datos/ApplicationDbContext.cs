using Microsoft.EntityFrameworkCore;
using CrudNet7MVC.Models;

namespace CrudNet7MVC.Datos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Contacto> Contactos { get; set; }

        // Configuración para asignar fecha automática al crear
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<Contacto>()
                .Where(e => e.State == EntityState.Added);

            foreach (var entry in entries)
            {
                entry.Entity.FechaCreacion = DateTime.Now;
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}