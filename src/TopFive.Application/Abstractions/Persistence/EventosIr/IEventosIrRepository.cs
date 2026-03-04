using TopFive.Domain.Entities;
using TopFive.Domain.Enums;

namespace TopFive.Application.Abstractions.Persistence.EventosIr;

public interface IEventosIrRepository : IRepositoryBase
{
    Task AddAsync(EventosIR evento, CancellationToken ct = default);

    Task MarkPublicadoAsync(long eventoId, CancellationToken ct = default);
}