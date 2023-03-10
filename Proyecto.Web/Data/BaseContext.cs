using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Proyecto.Web.Data.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Proyecto.Web.Data
{
    public class BaseContext : IdentityDbContext<Usuario>
    {
        public BaseContext(DbContextOptions<BaseContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

        public DbSet<Institucion> InstitucionSet { get; set; }
        public DbSet<Sociedad> SociedadSet { get; set; }
        public DbSet<Cargo> CargoSet { get; set; }
        public DbSet<Empleado> EmpleadoSet { get; set; }
        public DbSet<Carnetizacion> CarnetizacionSet { get; set; }

        public DbSet<ExcelCarnetViejos> ExcelCarnetViejoSet { get; set; }


        public virtual async Task<int> SaveChangesAsync(string usuarioId = null)
        {
            Auditar(usuarioId);
            return await base.SaveChangesAsync();
        }

        private void Auditar(string usuarioId)
        {
            var horaActual = DateTimeOffset.UtcNow;

            var estadosEntidad = ChangeTracker.Entries().Where(
                x => x.Entity is EntidadBase
                && (
                        x.State == EntityState.Added
                        || x.State == EntityState.Modified
                        || x.State == EntityState.Deleted
                   )
                );

            foreach (var entry in estadosEntidad)
            {
                var entidad = entry.Entity as EntidadBase;

                if (entidad != null)
                {
                    if (entry.State == EntityState.Added)
                    {
                        entidad.FechaCreacion = horaActual;
                        entidad.UsuarioCreacion = usuarioId;
                    }
                    else if (entidad is EntidadBase && ((EntidadBase)entidad).Eliminada)
                    {
                        entidad.FechaEliminacion = horaActual;
                        entidad.UsuarioEliminacion = usuarioId;
                    }

                    Entry(entidad).Property(x => x.FechaCreacion).IsModified = false;
                    Entry(entidad).Property(x => x.UsuarioCreacion).IsModified = false;

                    entidad.FechaCreacion = horaActual;
                    entidad.UsuarioModificacion = usuarioId;
                }
            }
        }
        }
}
