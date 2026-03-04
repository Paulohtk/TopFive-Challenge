using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
    public class RebalanceamentosConfiguration : IEntityTypeConfiguration<Rebalanceamentos>
    {
        public void Configure(EntityTypeBuilder<Rebalanceamentos> e)
        {
            e.ToTable("Rebalanceamentos");
            e.HasKey(x => x.Id);

            e.Property(x => x.ClienteId).HasColumnType("BIGINT").IsRequired();
            e.Property(x => x.Tipo).HasConversion<int>().IsRequired();

            e.Property(x => x.TickerVendido).HasColumnType("VARCHAR(10)").IsRequired();
            e.Property(x => x.TickerComprado).HasColumnType("VARCHAR(10)").IsRequired();
            e.Property(x => x.ValorVenda).HasPrecision(18, 2).IsRequired();
            e.Property(x => x.DataRebalanceamento).HasColumnType("DATETIME").IsRequired();

            e.HasOne(x => x.Cliente)
             .WithMany(x => x.Rebalanceamentos)
             .HasForeignKey(x => x.ClienteId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => new { x.ClienteId, x.DataRebalanceamento });
        }
    }




}
