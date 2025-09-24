using InventarioAlmacen.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioEmbotelladora.Models
{
    public class InventarioContext : DbContext
    {
        public InventarioContext(DbContextOptions<InventarioContext> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
        public DbSet<Produccion> Producciones { get; set; }
        public DbSet<DetalleProduccion> DetalleProducciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>().HasKey(p => p.Codigo);

            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.Producto)
                .WithMany(p => p.Movimientos)
                .HasForeignKey(m => m.Codigo);

            modelBuilder.Entity<DetalleProduccion>()
                .HasOne(dp => dp.Producto)
                .WithMany(p => p.DetallesProduccion)
                .HasForeignKey(dp => dp.Codigo);

            modelBuilder.Entity<DetalleProduccion>()
                .HasOne(dp => dp.Produccion)
                .WithMany(pr => pr.DetallesProduccion)
                .HasForeignKey(dp => dp.ProduccionId);
        }
    }
}
