using Golabgiri.Domain.Constants;
using Golabgiri.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Configurations;

public class TransactionConfiguration:IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ConfigureBaseEntityId();
  
        builder.Property(c=>c.CustomerId)
            .IsRequired();
        
        builder.Property(c=>c.DateTime)
            .IsRequired();    
        
        builder.Property(c=>c.TransactionType)
            .IsRequired();
        
        builder.Property(c=>c.TotalAmount)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasMaxLength(BaseConstant.DescriptionMaxLength);
    }
}