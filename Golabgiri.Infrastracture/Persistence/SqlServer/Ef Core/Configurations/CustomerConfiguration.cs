using Golabgiri.Domain.Constants;
using Golabgiri.Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Configurations;

public class CustomerConfiguration:IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ConfigureBaseProperties();
        
        builder.Property(c => c.Family)
            .HasMaxLength(BaseConstant.NameMaxLength)
            .IsRequired(false);

        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(CustomerConstant.PhoneNumberMaxLength)
            .IsRequired();
        
        builder.Property(c => c.Address)
            .HasMaxLength(CustomerConstant.AddressMaxLength)
            .IsRequired(false);
        
        builder.Property(c => c.Debit)
            .IsRequired();
        
        builder.Property(c => c.Credit)
            .IsRequired();
        
        builder.Property(c => c.CustomerType)
            .IsRequired();
    }
}