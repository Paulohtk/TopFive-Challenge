using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Configurations
{
 
    public class ClienteConfiguration : IEntityTypeConfiguration<Clientes>
    {
        public void Configure(EntityTypeBuilder<Clientes> e)
        {
            e.ToTable("Clientes");
            e.HasKey(x => x.Id);

            e.Property(x => x.Nome).HasColumnType("VARCHAR(200)").IsRequired();
            e.Property(x => x.CPF).HasColumnType("VARCHAR(11)").IsRequired();
            e.Property(x => x.Email).HasColumnType("VARCHAR(200)").IsRequired();
            e.Property(x => x.ValorMensal).HasPrecision(18, 2).IsRequired();
            e.Property(x => x.Ativo).HasColumnType("TINYINT(1)").HasDefaultValue(true).IsRequired();
            e.Property(x => x.DataAdesao).HasColumnType("DATETIME").IsRequired();

            e.HasIndex(x => x.CPF).IsUnique().HasDatabaseName("UX_Clientes_CPF"); ;

            // 1:1 Clientes -> ContasGraficas (FILHOTE)
            e.HasOne(x => x.ContaGraficaFilhote)
             .WithOne(x => x.Cliente)
             .HasForeignKey<ContasGraficas>(x => x.ClienteId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }




}
