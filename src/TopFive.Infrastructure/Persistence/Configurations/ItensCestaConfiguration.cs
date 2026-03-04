using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
    public class ItensCestaConfiguration : IEntityTypeConfiguration<ItensCesta>
    {
        public void Configure(EntityTypeBuilder<ItensCesta> e)
        {
            e.ToTable("ItensCesta");
            e.HasKey(x => x.Id);

            e.Property(x => x.CestaId).HasColumnType("BIGINT").IsRequired();
            e.Property(x => x.Ticker).HasColumnType("VARCHAR(10)").IsRequired();
            e.Property(x => x.Percentual).HasPrecision(5, 2).IsRequired();

            e.HasIndex(x => new { x.CestaId, x.Ticker }).IsUnique();
        }
    }




}
