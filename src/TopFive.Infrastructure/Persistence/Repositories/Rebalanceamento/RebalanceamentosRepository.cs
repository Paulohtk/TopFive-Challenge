using Microsoft.EntityFrameworkCore;
using TopFive.Application.Abstractions.Persistence.Rebalanceamento;
using TopFive.Domain.Entities;
using TopFive.Domain.Enums;

namespace TopFive.Infrastructure.Persistence.Repositories.Rebalanceamento;

public sealed class RebalanceamentosRepository : RepositoryBase, IRebalanceamentosRepository
{
    public RebalanceamentosRepository(AppDbContext db) : base(db) { }

    public Task AddAsync(Rebalanceamentos r, CancellationToken ct = default)
    {
        Db.Rebalanceamentos.Add(r);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsMudancaCestaAplicadaAsync(DateTime dataCriacaoCestaAtivaUtc, CancellationToken ct = default)
        => Db.Rebalanceamentos
            .AsNoTracking()
            .AnyAsync(x => x.Tipo == TipoRebalanceamento.MUDANCA_CESTA
                        && x.DataRebalanceamento >= dataCriacaoCestaAtivaUtc, ct);

    public async Task<decimal> SumVendasMesAsync(long clienteId, int ano, int mes, CancellationToken ct = default)
    {
        var ini = new DateTime(ano, mes, 1, 0, 0, 0, DateTimeKind.Utc);
        var fim = ini.AddMonths(1);

        var total = await Db.Rebalanceamentos
            .AsNoTracking()
            .Where(x => x.ClienteId == clienteId
                     && x.DataRebalanceamento >= ini
                     && x.DataRebalanceamento < fim
                     && x.ValorVenda > 0)
            .SumAsync(x => (decimal?)x.ValorVenda, ct);

        return total ?? 0m;
    }
}