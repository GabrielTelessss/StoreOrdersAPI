using Microsoft.EntityFrameworkCore;
using StoreOrdersApi.Domain;

namespace StoreOrdersApi.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Seller> Sellers => Set<Seller>();
    public DbSet<Manager> Managers => Set<Manager>();
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Status).HasConversion<int>();
            entity.Property(o => o.Description).HasMaxLength(500);
            entity.HasMany(o => o.Items)
                  .WithOne(i => i.Order!)
                  .HasForeignKey(i => i.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(o => o.Customer)
                  .WithMany()
                  .HasForeignKey(o => o.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.Seller)
                  .WithMany()
                  .HasForeignKey(o => o.SellerId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Configurações de auditoria
            entity.Property(o => o.CriadoEm).IsRequired();
            entity.Property(o => o.CriadoPor).HasMaxLength(200);
            entity.Property(o => o.AtualizadoPor).HasMaxLength(200);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(i => i.Id);
            
            // Configurações de auditoria
            entity.Property(i => i.CriadoEm).IsRequired();
            entity.Property(i => i.CriadoPor).HasMaxLength(200);
            entity.Property(i => i.AtualizadoPor).HasMaxLength(200);
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Sku).IsRequired().HasMaxLength(50);
            entity.Property(i => i.Name).IsRequired().HasMaxLength(200);
            entity.Property(i => i.Description).HasMaxLength(1000);
            entity.Property(i => i.UnitPrice).HasPrecision(18, 2);
            
            // Índice único para SKU
            entity.HasIndex(i => i.Sku).IsUnique();
            
            // Configurações de auditoria
            entity.Property(i => i.CriadoEm).IsRequired();
            entity.Property(i => i.CriadoPor).HasMaxLength(200);
            entity.Property(i => i.AtualizadoPor).HasMaxLength(200);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Number).HasMaxLength(30);
            entity.Property(c => c.Cpf).HasMaxLength(14);
            entity.Property(c => c.Address).HasMaxLength(300);
            
            // Configurações de auditoria
            entity.Property(c => c.CriadoEm).IsRequired();
            entity.Property(c => c.CriadoPor).HasMaxLength(200);
            entity.Property(c => c.AtualizadoPor).HasMaxLength(200);
        });

        modelBuilder.Entity<Seller>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).IsRequired().HasMaxLength(200);
            entity.Property(s => s.Cpf).IsRequired().HasMaxLength(14);

            // Configurações de auditoria
            entity.Property(s => s.CriadoEm).IsRequired();
            entity.Property(s => s.CriadoPor).HasMaxLength(200);
            entity.Property(s => s.AtualizadoPor).HasMaxLength(200);
        });

        modelBuilder.Entity<Manager>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Name).IsRequired().HasMaxLength(200);
            entity.Property(m => m.Email).IsRequired().HasMaxLength(200);
            entity.Property(m => m.PasswordHash).IsRequired().HasMaxLength(200);
            entity.HasIndex(m => m.Email).IsUnique();

            // Configurações de auditoria
            entity.Property(m => m.CriadoEm).IsRequired();
            entity.Property(m => m.CriadoPor).HasMaxLength(200);
            entity.Property(m => m.AtualizadoPor).HasMaxLength(200);
        });
    }
}