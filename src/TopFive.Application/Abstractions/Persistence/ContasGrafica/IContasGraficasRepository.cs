
using TopFive.Domain.Entities;

namespace TopFive.Application.Abstractions.Persistence.ContasGrafica;

public interface IContasGraficasRepository : IRepositoryBase
{
    Task<ContasGraficas?> GetMasterAsync(CancellationToken ct = default);
    Task<ContasGraficas> EnsureMasterAsync(CancellationToken ct = default);
    Task AddAsync(ContasGraficas conta, CancellationToken ct = default);

}