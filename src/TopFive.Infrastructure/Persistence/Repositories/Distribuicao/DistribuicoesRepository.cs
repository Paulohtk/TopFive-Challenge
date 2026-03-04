using TopFive.Application.Abstractions.Persistence.Distribuicao;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Repositories.Distribuicao;

public sealed class DistribuicoesRepository : RepositoryBase, IDistribuicoesRepository
{
    public DistribuicoesRepository(AppDbContext db) : base(db) { }

    public Task AddAsync(Distribuicoes d, CancellationToken ct = default)
    {
        Db.Distribuicoes.Add(d);
        return Task.CompletedTask;
    }


}