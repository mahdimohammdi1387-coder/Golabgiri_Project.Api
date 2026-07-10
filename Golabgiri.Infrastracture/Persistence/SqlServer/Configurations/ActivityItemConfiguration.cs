using Golabgiri.Domain.Entities.ActivitiesItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Configurations;

public class ActivityItemConfiguration:IEntityTypeConfiguration<ActivitiesItem>
{
    public void Configure(EntityTypeBuilder<ActivitiesItem> builder)
    {
        builder.ConfigureBaseEntityId();
        
        builder.Property(c=>c.ActivityItem)
            .IsRequired();
        
        builder.Property(c=>c.ActivityId)
            .IsRequired();
        
        builder.Property(c=>c.ProductId)
            .IsRequired();
        
        builder.Property(c=>c.ProductUnitId)
            .IsRequired();
        
        builder.Property(c=>c.Value)
            .IsRequired();
        
        builder.Property(c=>c.UnitPrice)
            .IsRequired();
        
        builder.Property(c=>c.TotalAmount)
            .IsRequired();
    }
}