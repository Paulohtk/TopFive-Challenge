using Microsoft.EntityFrameworkCore;
using TopFive.Application.Abstractions.Persistence.Custodia;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Repositories.Custodia;

public sealed class CustodiasRepository : RepositoryBase, ICustodiasRepository
{
    public CustodiasRepository(AppDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Custodias>> ListByContaAsync(long contaGraficaId, CancellationToken ct = default)
        => await Db.Custodias
            .AsNoTracking()
            .Where(x => x.ContaGraficaId == contaGraficaId)
            .OrderBy(x => x.Ticker)
            .ToListAsync(ct);

    public Task<Custodias?> GetByContaAndTickerAsync(long contaGraficaId, string ticker, CancellationToken ct = default)
        => Db.Custodias.FirstOrDefaultAsync(x => x.ContaGraficaId == contaGraficaId && x.Ticker == ticker, ct);

    public Task AddAsync(Custodias custodia, CancellationToken ct = default)
    {
        Db.Custodias.Add(custodia);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Custodias custodia, CancellationToken ct = default)
    {
        Db.Custodias.Update(custodia);
        return Task.CompletedTask;
    }

    public Task<List<Custodias>> ListByContaForUpdateAsync(long contaGraficaId, CancellationToken ct = default)
    => Db.Custodias
        .Where(x => x.ContaGraficaId == contaGraficaId)
        .OrderBy(x => x.Ticker)
        .ToListAsync(ct);
}