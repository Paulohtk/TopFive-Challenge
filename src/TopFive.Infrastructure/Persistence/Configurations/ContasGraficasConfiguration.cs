using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
    public class ContasGraficasConfiguration : IEntityTypeConfiguration<ContasGraficas>
    {
        public void Configure(EntityTypeBuilder<ContasGraficas> e)
        {
            e.ToTable("ContasGraficas");
            e.HasKey(x => x.Id);

            e.Property(x => x.ClienteId).HasColumnType("BIGINT").IsRequired(false);
            e.Property(x => x.NumeroConta).HasColumnType("VARCHAR(20)").IsRequired();
            e.Property(x => x.Tipo).HasConversion<int>().IsRequired();
            e.Property(x => x.DataCriacao).HasColumnType("DATETIME").IsRequired();

            e.HasIndex(x => x.NumeroConta).IsUnique();

            // Reforço do diagrama: (ClienteId, Tipo) único ajuda a garantir 1 conta por tipo por cliente.
            // MASTER tem ClienteId null; null permite múltiplos, então o "1 MASTER" você garante por seed/regra.
            e.HasIndex(x => new { x.ClienteId, x.Tipo }).IsUnique();
        }
    }




}
