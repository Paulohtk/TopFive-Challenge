using TopFive.Domain.Entities;

namespace TopFive.Application.Abstractions.Persistence.Cesta;

public interface ICestasRepository : IRepositoryBase
{
    Task<CestasRecomendacao?> GetAtivaAsync(CancellationToken ct);
    Task<List<CestasRecomendacao>> GetHistoricoAsync(CancellationToken ct);
    Task AddAsync(CestasRecomendacao cesta, CancellationToken ct);
}
