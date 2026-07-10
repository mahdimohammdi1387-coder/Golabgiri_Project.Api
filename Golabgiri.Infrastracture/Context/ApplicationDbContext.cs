using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Customers;
using Golabgiri.Domain.Entities.Logins;
using Golabgiri.Domain.Entities.Payments;
using Golabgiri.Domain.Entities.Productions;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Entities.Transactions;
using Golabgiri.Domain.Entities.Units;
using Microsoft.EntityFrameworkCore;

namespace Golabgiri.Infrastracture.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Production> Productions { get; set; }
    public DbSet<ActivitiesItem> ActivitiesItems { get; set; }
    public DbSet<Login> Logins { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Unit> Units { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        #region Relations

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Transaction)
            .WithMany(b => b.Payment)
            .HasForeignKey(p => p.TransactionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ActivitiesItem>()
            .HasOne(p => p.Product)
            .WithMany(b => b.ActivitiesItems)
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<ActivitiesItem>()
            .HasOne(p => p.Transaction)
            .WithMany(b => b.ActivitiesItem)
            .HasForeignKey(p => p.ActivityId)
            .OnDelete(DeleteBehavior.Restrict);
        
            modelBuilder.Entity<ActivitiesItem>()
            .HasOne(p => p.Production)
            .WithMany(b => b.ActivitiesItem)
            .HasForeignKey(p => p.ActivityId)
            .OnDelete(DeleteBehavior.Restrict);
            
        modelBuilder.Entity<ActivitiesItem>()
            .HasOne(p => p.Unit)
            .WithMany(b => b.ActivitiesItem)
            .HasForeignKey(p => p.ProductUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Unit)
            .WithMany(b => b.Product)
            .HasForeignKey(p => p.ProductUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Production>()
            .HasOne(p => p.Product)
            .WithMany(b => b.Productions)
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Production>()
            .HasOne(p => p.Unit)
            .WithMany(b => b.Production)
            .HasForeignKey(p => p.UnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transaction>()
            .HasOne(p => p.Customer)
            .WithMany(b => b.Transactions)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion
    }
    
}