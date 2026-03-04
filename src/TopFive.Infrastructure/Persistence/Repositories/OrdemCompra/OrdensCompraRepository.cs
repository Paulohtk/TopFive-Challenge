using Microsoft.EntityFrameworkCore;
using TopFive.Application.Abstractions.Persistence.OrdemCompra;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Repositories.OrdemCompra;

public sealed class OrdensCompraRepository : RepositoryBase, IOrdensCompraRepository, IOrdensCompraLookup
{
    public OrdensCompraRepository(AppDbContext db) : base(db) { }

    public async Task<long> GetOrdemIdAsync(long contaMasterId, string ticker, DateOnly dataExecucao, CancellationToken ct)
    {
        var dt = dataExecucao.ToDateTime(TimeOnly.MinValue);

        var id = await Db.OrdensCompra
            .AsNoTracking()
            .Where(x => x.ContaMasterId == contaMasterId && x.Ticker == ticker && x.DataExecucao == dt)
            .OrderBy(x => x.Id)
            .Select(x => (long?)x.Id)
            .FirstOrDefaultAsync(ct);

        if (id is null)
            throw new InvalidOperationException($"OrdemCompra nao encontrada para ticker {ticker} na data {dataExecucao:yyyy-MM-dd}.");

        return id.Value;
    }

    public Task<bool> ExistsByDataExecucaoAsync(DateOnly dataExecucao, CancellationToken ct = default)
    {
        var dt = dataExecucao.ToDateTime(TimeOnly.MinValue);
        return Db.OrdensCompra.AsNoTracking().AnyAsync(x => x.DataExecucao == dt, ct);
    }

    public Task AddAsync(OrdensCompra ordem, CancellationToken ct = default)
    {
        Db.OrdensCompra.Add(ordem);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<OrdensCompra>> ListByContaEDataAsync(
        long contaMasterId,
        DateOnly dataExecucao,
        CancellationToken ct = default)
    {
        var dt = dataExecucao.ToDateTime(TimeOnly.MinValue);

        return await Db.OrdensCompra
            .AsNoTracking()
            .Where(x => x.ContaMasterId == contaMasterId && x.DataExecucao == dt)
            .OrderBy(x => x.Ticker)
            .ToListAsync(ct);
    }
}