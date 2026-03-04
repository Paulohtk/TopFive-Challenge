using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Clientes> Clientes => Set<Clientes>();
        public DbSet<ContasGraficas> ContasGraficas => Set<ContasGraficas>();
        public DbSet<Custodias> Custodias => Set<Custodias>();
        public DbSet<OrdensCompra> OrdensCompra => Set<OrdensCompra>();
        public DbSet<Distribuicoes> Distribuicoes => Set<Distribuicoes>();
        public DbSet<CestasRecomendacao> CestasRecomendacao => Set<CestasRecomendacao>();
        public DbSet<ItensCesta> ItensCesta => Set<ItensCesta>();
        public DbSet<EventosIR> EventosIR => Set<EventosIR>();
        public DbSet<Cotacoes> Cotacoes => Set<Cotacoes>();
        public DbSet<Rebalanceamentos> Rebalanceamentos => Set<Rebalanceamentos>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
