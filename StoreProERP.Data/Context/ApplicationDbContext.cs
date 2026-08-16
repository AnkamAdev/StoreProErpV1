using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Configurations;
using StoreProERP.Data.Entities;

namespace StoreProERP.Data.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Brand> Brands => Set<Brand>();

    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseDetail> PurchaseDetails => Set<PurchaseDetail>();

    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleDetail> SaleDetails => Set<SaleDetail>();

    public DbSet<SalesReturn> SalesReturns  => Set<SalesReturn>();

    public DbSet<SalesReturnDetail> SalesReturnDetails   => Set<SalesReturnDetail>();

    public DbSet<PurchaseReturn> PurchaseReturns    => Set<PurchaseReturn>();

    public DbSet<PurchaseReturnDetail> PurchaseReturnDetails        => Set<PurchaseReturnDetail>();

    public DbSet<StockMovement> StockMovements    => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());

        base.OnModelCreating(modelBuilder);
    }

}
