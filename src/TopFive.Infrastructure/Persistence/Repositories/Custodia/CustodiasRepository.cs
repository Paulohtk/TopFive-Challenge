using Microsoft.EntityFrameworkCore;
using TopFive.Application.Abstractions.Persistence.Custodia;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Repositories.Custodia;

public sealed class CustodiasRepository : RepositoryBase, ICustodiasRepository
{
    public CustodiasRepository(AppDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Custodias>> ListByContaAsync(long contaGraficaId, CancellationToken ct = default)
    {
        return await Db.Custodias
            .Where(x => x.ContaGraficaId == contaGraficaId)
            .AsNoTracking()
            .OrderBy(x => x.Ticker)
            .ToListAsync(ct);
    }
}