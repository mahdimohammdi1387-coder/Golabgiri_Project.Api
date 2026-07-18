using Golabgiri.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Configurations;

public class ProductConfiguration:IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ConfigureBaseProperties();
        
        builder.Property(c=>c.Value)
            .IsRequired();
        
        builder.Property(c=>c.UnitPrice)
            .IsRequired();
        
        builder.Property(c=>c.ProductUnitId)
            .IsRequired();
    }
}