namespace TopFive.Application.Abstractions.Persistence;

public interface ITransactionManager
{
    Task<IAsyncDisposable> BeginAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);
}