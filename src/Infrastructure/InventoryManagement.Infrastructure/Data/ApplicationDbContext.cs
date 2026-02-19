using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<CompraCab> CompraCabs { get; set; }
        public DbSet<CompraDet> CompraDets { get; set; }
        public DbSet<VentaCab> VentaCabs { get; set; }
        public DbSet<VentaDet> VentaDets { get; set; }
        public DbSet<MovimientoCab> MovimientoCabs { get; set; }
        public DbSet<MovimientoDet> MovimientoDets { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Producto
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.ToTable("Productos");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id_producto");
                entity.Property(e => e.NombreProducto).IsRequired().HasMaxLength(200);
                entity.Property(e => e.NroLote).HasMaxLength(100);
                entity.Property(e => e.Costo).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PrecioVenta).HasColumnType("decimal(18,2)");
            });

            // CompraCab
            modelBuilder.Entity<CompraCab>(entity =>
            {
                entity.ToTable("CompraCab");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id_CompraCab");
                entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Igv).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
            });

            // CompraDet
            modelBuilder.Entity<CompraDet>(entity =>
            {
                entity.ToTable("CompraDet");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id_CompraDet");
                entity.Property(e => e.IdCompraCab).HasColumnName("Id_CompraCab");
                entity.Property(e => e.IdProducto).HasColumnName("Id_producto");
                entity.Property(e => e.Precio).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SubTotal).HasColumnName("Sub_Total").HasColumnType("decimal(18,2)");
                entity.Property(e => e.Igv).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Total).HasColumnType("decimal(18,2)");

                entity.HasOne(d => d.CompraCab)
                    .WithMany(p => p.CompraDets)
                    .HasForeignKey(d => d.IdCompraCab)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Producto)
                    .WithMany(p => p.CompraDets)
                    .HasForeignKey(d => d.IdProducto)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // VentaCab
            modelBuilder.Entity<VentaCab>(entity =>
            {
                entity.ToTable("VentaCab");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id_VentaCab");
                entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Igv).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
            });

            // VentaDet
            modelBuilder.Entity<VentaDet>(entity =>
            {
                entity.ToTable("VentaDet");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id_VentaDet");
                entity.Property(e => e.IdVentaCab).HasColumnName("Id_VentaCab");
                entity.Property(e => e.IdProducto).HasColumnName("Id_producto");
                entity.Property(e => e.Precio).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SubTotal).HasColumnName("Sub_Total").HasColumnType("decimal(18,2)");
                entity.Property(e => e.Igv).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Total).HasColumnType("decimal(18,2)");

                entity.HasOne(d => d.VentaCab)
                    .WithMany(p => p.VentaDets)
                    .HasForeignKey(d => d.IdVentaCab)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Producto)
                    .WithMany(p => p.VentaDets)
                    .HasForeignKey(d => d.IdProducto)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // MovimientoCab
            modelBuilder.Entity<MovimientoCab>(entity =>
            {
                entity.ToTable("MovimientoCab");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id_MovimientoCab");
                entity.Property(e => e.IdTipoMovimiento).HasColumnName("Id_TipoMovimiento");
                entity.Property(e => e.IdDocumentoOrigen).HasColumnName("Id_DocumentoOrigen");
            });

            // MovimientoDet
            modelBuilder.Entity<MovimientoDet>(entity =>
            {
                entity.ToTable("MovimientoDet");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id_MovimientoDet");
                entity.Property(e => e.IdMovimientoCab).HasColumnName("Id_movimientocab");
                entity.Property(e => e.IdProducto).HasColumnName("Id_Producto");

                entity.HasOne(d => d.MovimientoCab)
                    .WithMany(p => p.MovimientoDets)
                    .HasForeignKey(d => d.IdMovimientoCab)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Producto)
                    .WithMany(p => p.MovimientoDets)
                    .HasForeignKey(d => d.IdProducto)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Role).HasMaxLength(50);
            });

            // Seed data
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@inventory.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
