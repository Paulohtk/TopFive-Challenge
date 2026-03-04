using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
    public class CestasRecomendacaoConfiguration : IEntityTypeConfiguration<CestasRecomendacao>
    {
        public void Configure(EntityTypeBuilder<CestasRecomendacao> e)
        {
            e.ToTable("CestasRecomendacao");
            e.HasKey(x => x.Id);

            e.Property(x => x.Nome).HasColumnType("VARCHAR(100)").IsRequired();
            e.Property(x => x.Ativa).HasColumnType("TINYINT(1)").IsRequired();
            e.Property(x => x.DataCriacao).HasColumnType("DATETIME").IsRequired();
            e.Property(x => x.DataDesativacao).HasColumnType("DATETIME").IsRequired(false);

            e.HasMany(x => x.ItensCesta)
             .WithOne(x => x.Cesta)
             .HasForeignKey(x => x.CestaId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => x.Ativa);
        }
    }




}
