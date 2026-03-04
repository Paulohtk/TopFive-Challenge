using TopFive.Domain.Entities;

namespace TopFive.Application.Abstractions.Persistence.Distribuicao;

public interface IDistribuicoesRepository : IRepositoryBase
{
    Task AddAsync(Distribuicoes d, CancellationToken ct = default);
}