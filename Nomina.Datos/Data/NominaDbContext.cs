using Microsoft.EntityFrameworkCore;
using Nomina.Datos.CodeFirst;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nomina.Datos.Data
{
    public class NominaDbContext: DbContext
    {
        public NominaDbContext(DbContextOptions<NominaDbContext> options) : base(options)
        {

        }

        public DbSet<Bitacora> bitacora {get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración para la propiedad Sueldo en la entidad Bitacora
            modelBuilder.Entity<Bitacora>()
                .Property(b => b.Sueldo)
                .HasPrecision(18, 2); // 18 dígitos en total, 2 después del punto decimal
        }

    }
}
