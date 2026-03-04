using TopFive.Domain.Entities;

namespace TopFive.Application.Abstractions.Persistence.OrdemCompra;

public interface IOrdensCompraRepository : IRepositoryBase
{
    Task<bool> ExistsByDataExecucaoAsync(DateOnly dataExecucao, CancellationToken ct = default);
    Task AddAsync(OrdensCompra ordem, CancellationToken ct = default);

    Task<IReadOnlyList<OrdensCompra>> ListByContaEDataAsync(
        long contaMasterId,
        DateOnly dataExecucao,
        CancellationToken ct = default);


}