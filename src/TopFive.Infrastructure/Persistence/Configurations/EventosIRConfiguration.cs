using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
    public class EventosIRConfiguration : IEntityTypeConfiguration<EventosIR>
    {
        public void Configure(EntityTypeBuilder<EventosIR> e)
        {
            e.ToTable("EventosIR");
            e.HasKey(x => x.Id);

            e.Property(x => x.ClienteId).HasColumnType("BIGINT").IsRequired();
            e.Property(x => x.Tipo).HasConversion<int>().IsRequired();
            e.Property(x => x.ValorBase).HasPrecision(18, 2).IsRequired();
            e.Property(x => x.ValorIR).HasPrecision(18, 2).IsRequired();
            e.Property(x => x.PublicadoKafka).HasColumnType("TINYINT(1)").IsRequired();
            e.Property(x => x.DataEvento).HasColumnType("DATETIME").IsRequired();

            e.HasOne(x => x.Cliente)
             .WithMany(x => x.EventosIR)
             .HasForeignKey(x => x.ClienteId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => new { x.ClienteId, x.DataEvento });
        }
    }




}
