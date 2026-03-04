using Microsoft.EntityFrameworkCore.Storage;
using TopFive.Application.Abstractions.Persistence;

namespace TopFive.Infrastructure.Persistence;

public sealed class TransactionManager : ITransactionManager
{
    private readonly AppDbContext _db;
    private IDbContextTransaction? _tx;

    public TransactionManager(AppDbContext db) => _db = db;

    public async Task<IAsyncDisposable> BeginAsync(CancellationToken ct = default)
    {
        _tx = await _db.Database.BeginTransactionAsync(ct);
        return _tx;
    }

    public Task CommitAsync(CancellationToken ct = default)
        => _tx?.CommitAsync(ct) ?? Task.CompletedTask;

    public Task RollbackAsync(CancellationToken ct = default)
        => _tx?.RollbackAsync(ct) ?? Task.CompletedTask;
}