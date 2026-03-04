using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
    public class DistribuicoesConfiguration : IEntityTypeConfiguration<Distribuicoes>
    {
        public void Configure(EntityTypeBuilder<Distribuicoes> e)
        {
            e.ToTable("Distribuicoes");
            e.HasKey(x => x.Id);

            e.Property(x => x.OrdemCompraId).HasColumnType("BIGINT").IsRequired();
            e.Property(x => x.CustodiaFilhoteId).HasColumnType("BIGINT").IsRequired();
            e.Property(x => x.Ticker).HasColumnType("VARCHAR(10)").IsRequired();
            e.Property(x => x.Quantidade).HasColumnType("INT").IsRequired();
            e.Property(x => x.PrecoUnitario).HasPrecision(18, 4).IsRequired();
            e.Property(x => x.DataDistribuicao).HasColumnType("DATETIME").IsRequired();

            e.HasOne(x => x.OrdemCompra)
             .WithMany(x => x.Distribuicoes)
             .HasForeignKey(x => x.OrdemCompraId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.CustodiaFilhote)
             .WithMany(x => x.Distribuicoes)
             .HasForeignKey(x => x.CustodiaFilhoteId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.OrdemCompraId, x.CustodiaFilhoteId, x.Ticker });
        }
    }




}
