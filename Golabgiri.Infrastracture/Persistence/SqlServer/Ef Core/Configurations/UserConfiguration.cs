using Golabgiri.Domain.Constants;
using Golabgiri.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Configurations;

public class UserConfiguration:IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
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