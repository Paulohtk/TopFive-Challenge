using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
    public class CustodiasConfiguration : IEntityTypeConfiguration<Custodias>
    {
        public void Configure(EntityTypeBuilder<Custodias> e)
        {
            e.ToTable("Custodias");
            e.HasKey(x => x.Id);

            e.Property(x => x.ContaGraficaId).HasColumnType("BIGINT").IsRequired();
            e.Property(x => x.Ticker).HasColumnType("VARCHAR(10)").IsRequired();
            e.Property(x => x.Quantidade).HasColumnType("INT").IsRequired();
            e.Property(x => x.PrecoMedio).HasPrecision(18, 4).IsRequired();
            e.Property(x => x.DataUltimaAtualizacao).HasColumnType("DATETIME").IsRequired();

            e.HasOne(x => x.ContaGrafica)
             .WithMany(x => x.Custodias)
             .HasForeignKey(x => x.ContaGraficaId)
             .OnDelete(DeleteBehavior.Cascade);

            // (ContaGraficaId, Ticker) único é essencial pra custódia por ativo
            e.HasIndex(x => new { x.ContaGraficaId, x.Ticker }).IsUnique();
        }
    }




}
