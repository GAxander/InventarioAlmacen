using Microsoft.EntityFrameworkCore;
using InventarioAlmacen.Models;

namespace InventarioAlmacen.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }

        public DbSet<ReporteProduccion> ReportesProduccion { get; set; }
        public DbSet<DetalleProduccion> DetallesProduccion { get; set; }
        public DbSet<ConsumoProduccion> ConsumosProduccion { get; set; }
        public DbSet<Operador> Operadores { get; set; }
        public DbSet<LineaProduccion> LineasProduccion { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Producto: clave primaria Codigo (string)
            modelBuilder.Entity<Producto>()
                .HasKey(p => p.Codigo);

            modelBuilder.Entity<Producto>()
                .Property(p => p.StockAlmacen)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Producto>()
                .Property(p => p.StockProduccion)
                .HasColumnType("decimal(18,2)");

            // Movimiento -> Producto por la columna Movimientos.Codigo (FK)
            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.Producto)
                .WithMany()               // si no tienes colección en Producto, .WithMany() está bien
                .HasForeignKey(m => m.Codigo)
                .HasPrincipalKey(p => p.Codigo);

            modelBuilder.Entity<Movimiento>()
                .Property(m => m.Cantidad)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Movimiento>()
                .Property(m => m.FechaMovimiento)
                .HasColumnType("date");
        }
    }
}
