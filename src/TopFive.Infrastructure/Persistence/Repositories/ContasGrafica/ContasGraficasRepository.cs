using Microsoft.EntityFrameworkCore;
using TopFive.Application.Abstractions.Persistence.ContasGrafica;
using TopFive.Domain.Entities;
using TopFive.Domain.Enums;

namespace TopFive.Infrastructure.Persistence.Repositories.ContasGrafica;

public sealed class ContasGraficasRepository : RepositoryBase, IContasGraficasRepository
{
    public ContasGraficasRepository(AppDbContext db) : base(db) { }

    public Task<ContasGraficas?> GetMasterAsync(CancellationToken ct = default)
        => Db.ContasGraficas.FirstOrDefaultAsync(x => x.Tipo == TipoContaGrafica.MASTER, ct);

    public async Task<ContasGraficas> EnsureMasterAsync(CancellationToken ct = default)
    {
        var master = await GetMasterAsync(ct);
        if (master is not null) return master;

        master = new ContasGraficas
        {
            ClienteId = null,
            NumeroConta = "MST-000001",
            Tipo = TipoContaGrafica.MASTER,
            DataCriacao = DateTime.UtcNow
        };

        Db.ContasGraficas.Add(master);
        await SaveAsync(ct);

        return master;
    }
    public Task AddAsync(ContasGraficas conta, CancellationToken ct = default)
    {
        Db.ContasGraficas.Add(conta);
        return Task.CompletedTask;
    }
}