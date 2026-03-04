using TopFive.Application.Abstractions.Persistence;

namespace TopFive.Infrastructure.Persistence.Repositories;

public abstract class RepositoryBase : IRepositoryBase
{
    protected readonly AppDbContext Db;

    protected RepositoryBase(AppDbContext db) => Db = db;

    public Task SaveAsync(CancellationToken ct = default)
        => Db.SaveChangesAsync(ct);
}