using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
    public class CotacoesConfiguration : IEntityTypeConfiguration<Cotacoes>
    {
        public void Configure(EntityTypeBuilder<Cotacoes> e)
        {
            e.ToTable("Cotacoes");
            e.HasKey(x => x.Id);

            e.Property(x => x.DataPregao).HasColumnType("DATE").IsRequired();
            e.Property(x => x.Ticker).HasColumnType("VARCHAR(10)").IsRequired();

            e.Property(x => x.PrecoAbertura).HasPrecision(18, 4).IsRequired();
            e.Property(x => x.PrecoFechamento).HasPrecision(18, 4).IsRequired();
            e.Property(x => x.PrecoMaximo).HasPrecision(18, 4).IsRequired();
            e.Property(x => x.PrecoMinimo).HasPrecision(18, 4).IsRequired();

            e.HasIndex(x => new { x.DataPregao, x.Ticker }).IsUnique();
        }
    }




}
