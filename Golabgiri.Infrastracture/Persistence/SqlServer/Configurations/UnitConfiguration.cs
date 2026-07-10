using Golabgiri.Domain.Constants;
using Golabgiri.Domain.Entities.Productions;
using Golabgiri.Domain.Entities.Units;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Configurations;

public class UnitConfiguration: IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ConfigureBaseProperties();
        
    }
}