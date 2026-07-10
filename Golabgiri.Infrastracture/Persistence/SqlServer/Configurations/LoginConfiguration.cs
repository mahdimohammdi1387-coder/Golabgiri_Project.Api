using Golabgiri.Domain.Constants;
using Golabgiri.Domain.Entities.Logins;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Configurations;

public class LoginConfiguration:IEntityTypeConfiguration<Login>
{
    public void Configure(EntityTypeBuilder<Login> builder)
    {
        builder.ConfigureBaseEntityId();

        builder.Property(x => x.UserName)
            .HasMaxLength(BaseConstant.NameMaxLength)
            .IsRequired();
        builder.Property(x => x.Password)
            .HasMaxLength(BaseConstant.NameMaxLength)
            .IsRequired();
    }
}