using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Customers;
using Golabgiri.Domain.Entities.Payments;
using Golabgiri.Domain.Entities.Productions;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Entities.Transactions;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace Golabgiri.Infrastracture.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Production> Productions { get; set; }
    public DbSet<ActivitiesItem> ActivitiesItems { get; set; }
    public DbSet<User> Logins { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Unit> Units { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        #region Relation
           modelBuilder.Entity<Product>()
               .HasMany(x=>x.Productions)
               .WithOne()
               .HasForeignKey(x => x.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
           
           modelBuilder.Entity<Production>()
               .HasMany(x=>x.ActivitiesItem)
               .WithOne()
               .HasForeignKey(x => x.ActivityId)
               .OnDelete(DeleteBehavior.Restrict);
           
           modelBuilder.Entity<Transaction>()
               .HasMany(x=>x.ActivitiesItem)
               .WithOne()
               .HasForeignKey(x=>x.ActivityId)
               .OnDelete(DeleteBehavior.Restrict);
           
           modelBuilder.Entity<Transaction>()
               .HasMany(x=>x.Payment)
               .WithOne()
               .HasForeignKey(x=>x.TransactionId)
               .OnDelete(DeleteBehavior.Restrict);
           
           modelBuilder.Entity<Unit>()
               .HasMany(x=>x.Product)
               .WithOne()
               .HasForeignKey(x=>x.ProductUnitId)
               .OnDelete(DeleteBehavior.Restrict);
           
           modelBuilder.Entity<Customer>()
               .HasMany(x=>x.Transactions)
               .WithOne()
               .HasForeignKey(x=>x.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);
           
        #endregion
    }
    
}