using TopFive.Domain.Entities;

namespace TopFive.Application.Abstractions.Persistence.Custodia;

public interface ICustodiasRepository : IRepositoryBase
{
    Task<IReadOnlyList<Custodias>> ListByContaAsync(long contaGraficaId, CancellationToken ct = default);
}