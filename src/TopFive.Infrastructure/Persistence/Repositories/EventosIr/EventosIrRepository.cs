using Microsoft.EntityFrameworkCore;
using TopFive.Application.Abstractions.Persistence.EventosIr;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Repositories.EventosIr;

public sealed class EventosIrRepository : RepositoryBase, IEventosIrRepository
{
    public EventosIrRepository(AppDbContext db) : base(db) { }

    public Task AddAsync(EventosIR evento, CancellationToken ct = default)
    {
        Db.EventosIR.Add(evento);
        return Task.CompletedTask;
    }

    public async Task MarkPublicadoAsync(long eventoId, CancellationToken ct = default)
    {
        var ev = await Db.EventosIR.FirstAsync(x => x.Id == eventoId, ct);
        ev.PublicadoKafka = true;
    }
}