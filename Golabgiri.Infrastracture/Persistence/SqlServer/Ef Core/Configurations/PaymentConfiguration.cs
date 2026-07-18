using Golabgiri.Domain.Entities.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Configurations;

public class PaymentConfiguration:IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ConfigureBaseEntityId();

        builder.Property(c => c.TransactionId)
            .IsRequired();

        builder.Property(c => c.Amount)
            .IsRequired();
        
        builder.Property(c=>c.DateTime)
            .IsRequired();
    }
}