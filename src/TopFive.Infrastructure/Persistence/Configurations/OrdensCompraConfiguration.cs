using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
    public class OrdensCompraConfiguration : IEntityTypeConfiguration<OrdensCompra>
    {
        public void Configure(EntityTypeBuilder<OrdensCompra> e)
        {
            e.ToTable("OrdensCompra");
            e.HasKey(x => x.Id);

            e.Property(x => x.ContaMasterId).HasColumnType("BIGINT").IsRequired();
            e.Property(x => x.Ticker).HasColumnType("VARCHAR(10)").IsRequired();
            e.Property(x => x.Quantidade).HasColumnType("INT").IsRequired();
            e.Property(x => x.PrecoUnitario).HasPrecision(18, 4).IsRequired();
            e.Property(x => x.TipoMercado).HasConversion<int>().IsRequired();
            e.Property(x => x.DataExecucao).HasColumnType("DATETIME").IsRequired();

            e.HasOne(x => x.ContaMaster)
             .WithMany(x => x.OrdensCompra)
             .HasForeignKey(x => x.ContaMasterId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.ContaMasterId, x.DataExecucao });
        }
    }




}
