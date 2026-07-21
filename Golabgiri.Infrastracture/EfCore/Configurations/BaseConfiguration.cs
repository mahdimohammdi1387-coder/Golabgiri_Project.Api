using Golabgiri.Domain.Constants;
using Golabgiri.Domain.Entities.Productions;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Domain.SharedKernels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.EfCore.Configurations;

public static class EntityTypeBuilderExtensions
{
    public static void ConfigureBaseProperties<TEntity>(this EntityTypeBuilder<TEntity> builder) 
        where TEntity : BaseEntity
    {
        builder.ConfigureBaseEntityId();
        
        builder.Property(x => x.Name)
            .HasMaxLength(BaseConstant.NameMaxLength)
            .IsRequired();
    }
    
    public static void ConfigureBaseEntityId<TEntity>(this EntityTypeBuilder<TEntity> builder) 
        where TEntity : BaseEntityId
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.IsDelete)
            .IsRequired();
    }
}
