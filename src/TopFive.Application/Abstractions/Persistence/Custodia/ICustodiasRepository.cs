using TopFive.Domain.Entities;

namespace TopFive.Application.Abstractions.Persistence.Custodia;

public interface ICustodiasRepository : IRepositoryBase
{
    Task<IReadOnlyList<Custodias>> ListByContaAsync(long contaGraficaId, CancellationToken ct = default);
    Task<Custodias?> GetByContaAndTickerAsync(long contaGraficaId, string ticker, CancellationToken ct = default);

    Task AddAsync(Custodias custodia, CancellationToken ct = default);

    Task UpdateAsync(Custodias custodia, CancellationToken ct = default);
    Task<List<Custodias>> ListByContaForUpdateAsync(long contaGraficaId, CancellationToken ct = default);
}