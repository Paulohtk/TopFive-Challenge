using Microsoft.EntityFrameworkCore;
using TopFive.Application.Abstractions.Persistence.Cesta;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Repositories.Cesta;

public sealed class CestasRepository : RepositoryBase, ICestasRepository
{
    public CestasRepository(AppDbContext db) : base(db) { }

    public Task<CestasRecomendacao?> GetAtivaAsync(CancellationToken ct)
        => Db.CestasRecomendacao
              .Include(x => x.ItensCesta)
              .FirstOrDefaultAsync(x => x.Ativa, ct);

    public Task<List<CestasRecomendacao>> GetHistoricoAsync(CancellationToken ct)
        => Db.CestasRecomendacao
              .Include(x => x.ItensCesta)
              .OrderByDescending(x => x.DataCriacao)
              .ToListAsync(ct);

    public Task AddAsync(CestasRecomendacao cesta, CancellationToken ct)
        => Db.CestasRecomendacao.AddAsync(cesta, ct).AsTask();

}