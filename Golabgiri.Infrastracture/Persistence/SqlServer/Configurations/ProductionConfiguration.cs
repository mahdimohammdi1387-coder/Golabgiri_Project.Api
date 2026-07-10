using Golabgiri.Domain.Constants;
using Golabgiri.Domain.Entities.Productions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Configurations;

public class ProductionConfiguration:IEntityTypeConfiguration<Production
>
{
    public void Configure(EntityTypeBuilder<Production> builder)
    {
        builder.ConfigureBaseEntityId();

        builder.Property(c=>c.ProductId)
            .IsRequired();
        
        builder.Property(c=>c.DateTime)
            .IsRequired();

        builder.Property(c => c.UnitPrice)
            .IsRequired();
            
        builder.Property(c=>c.TotalAmount)
            .IsRequired();
        
        builder.Property(c=>c.UnitId)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasMaxLength(BaseConstant.DescriptionMaxLength)
            .IsRequired(false);
    }
}