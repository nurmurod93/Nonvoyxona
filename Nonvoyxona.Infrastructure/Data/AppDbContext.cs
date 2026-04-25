using Microsoft.EntityFrameworkCore;
using Nonvoyxona.Core.Models;

namespace Nonvoyxona.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<RawMaterial> RawMaterials => Set<RawMaterial>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<ProductionAct> ProductionActs => Set<ProductionAct>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<SaleOrder> SaleOrders => Set<SaleOrder>();
    public DbSet<SaleOrderItem> SaleOrderItems => Set<SaleOrderItem>();
    public DbSet<CashTransaction> CashTransactions => Set<CashTransaction>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.SalePrice).HasPrecision(18, 2);
        });

        modelBuilder.Entity<RawMaterial>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.CurrentStock).HasPrecision(18, 3);
            e.Property(x => x.MinStock).HasPrecision(18, 3);
        });

        modelBuilder.Entity<Recipe>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.QuantityPer100).HasPrecision(18, 4);
            e.HasOne(x => x.Product).WithMany(p => p.Recipes).HasForeignKey(x => x.ProductId);
            e.HasOne(x => x.RawMaterial).WithMany(r => r.Recipes).HasForeignKey(x => x.RawMaterialId);
        });

        modelBuilder.Entity<ProductionAct>(e => {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Product).WithMany(p => p.ProductionActs).HasForeignKey(x => x.ProductId);
        });

        modelBuilder.Entity<Client>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.DebtAmount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<SaleOrder>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.HasOne(x => x.Client).WithMany(c => c.SaleOrders).HasForeignKey(x => x.ClientId);
        });

        modelBuilder.Entity<SaleOrderItem>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Ignore(x => x.TotalPrice);
            e.HasOne(x => x.Order).WithMany(o => o.Items).HasForeignKey(x => x.OrderId);
            e.HasOne(x => x.Product).WithMany(p => p.SaleOrderItems).HasForeignKey(x => x.ProductId);
        });

        modelBuilder.Entity<CashTransaction>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.Amount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Supplier>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.DebtToSupplier).HasPrecision(18, 2);
        });

        modelBuilder.Entity<StockMovement>(e => {
            e.HasKey(x => x.Id);
            e.Property(x => x.Quantity).HasPrecision(18, 3);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasOne(x => x.RawMaterial).WithMany(r => r.StockMovements).HasForeignKey(x => x.RawMaterialId);
            e.HasOne(x => x.Supplier).WithMany(s => s.StockMovements).HasForeignKey(x => x.SupplierId);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Patir non", Category = "Non", SalePrice = 2500, IsActive = true },
            new Product { Id = 2, Name = "Oq non (lipioshka)", Category = "Non", SalePrice = 2000, IsActive = true },
            new Product { Id = 3, Name = "Somsa", Category = "Somsa", SalePrice = 4000, IsActive = true },
            new Product { Id = 4, Name = "Tort", Category = "Shirinlik", SalePrice = 45000, IsActive = true },
            new Product { Id = 5, Name = "Baranki", Category = "Boshqa", SalePrice = 3000, IsActive = true }
        );

        modelBuilder.Entity<RawMaterial>().HasData(
            new RawMaterial { Id = 1, Name = "Un (yuqori nav)", Unit = "kg", CurrentStock = 1250, MinStock = 200 },
            new RawMaterial { Id = 2, Name = "Yog' (o'simlik)", Unit = "L", CurrentStock = 48, MinStock = 20 },
            new RawMaterial { Id = 3, Name = "Xamirturush", Unit = "kg", CurrentStock = 12, MinStock = 3 },
            new RawMaterial { Id = 4, Name = "Tuz", Unit = "kg", CurrentStock = 3.5m, MinStock = 5 },
            new RawMaterial { Id = 5, Name = "Shakar", Unit = "kg", CurrentStock = 85, MinStock = 20 },
            new RawMaterial { Id = 6, Name = "Suv", Unit = "L", CurrentStock = 9999, MinStock = 0 }
        );

        modelBuilder.Entity<Recipe>().HasData(
            new Recipe { Id = 1,  ProductId = 1, RawMaterialId = 1, QuantityPer100 = 28.5m },
            new Recipe { Id = 2,  ProductId = 1, RawMaterialId = 2, QuantityPer100 = 1.2m },
            new Recipe { Id = 3,  ProductId = 1, RawMaterialId = 3, QuantityPer100 = 0.3m },
            new Recipe { Id = 4,  ProductId = 1, RawMaterialId = 4, QuantityPer100 = 0.45m },
            new Recipe { Id = 5,  ProductId = 1, RawMaterialId = 6, QuantityPer100 = 14.0m },
            new Recipe { Id = 6,  ProductId = 2, RawMaterialId = 1, QuantityPer100 = 32.0m },
            new Recipe { Id = 7,  ProductId = 2, RawMaterialId = 2, QuantityPer100 = 0.8m },
            new Recipe { Id = 8,  ProductId = 2, RawMaterialId = 3, QuantityPer100 = 0.35m },
            new Recipe { Id = 9,  ProductId = 2, RawMaterialId = 4, QuantityPer100 = 0.52m },
            new Recipe { Id = 10, ProductId = 2, RawMaterialId = 6, QuantityPer100 = 16.5m }
        );

        modelBuilder.Entity<Client>().HasData(
            new Client { Id = 1, Name = "Toshkent-1 do'koni", Type = "Tochka",  Phone = "+998901234567", IsActive = true },
            new Client { Id = 2, Name = "Abdullayev B.",       Type = "Chakana", Phone = "+998901234568", IsActive = true },
            new Client { Id = 3, Name = "Chilonzor bozori",    Type = "Ulgurji", Phone = "+998901234569", IsActive = true }
        );

        modelBuilder.Entity<Supplier>().HasData(
            new Supplier { Id = 1, Name = "Unon ombori",      Phone = "+998901234570", IsActive = true },
            new Supplier { Id = 2, Name = "Yog' ta'minotchi", Phone = "+998901234571", IsActive = true }
        );
    }
}
