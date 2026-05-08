using Microsoft.EntityFrameworkCore;

namespace BakeryAPI;

public class BakeryContext : DbContext
{
    public BakeryContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    public DbSet<Supplier> Suppliers { get; set; }

    public DbSet<SupplierProduct> SupplierProducts { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SupplierProduct>()
            .HasKey(sp => new { sp.SupplierId, sp.ProductId });

        base.OnModelCreating(modelBuilder);
    }
}