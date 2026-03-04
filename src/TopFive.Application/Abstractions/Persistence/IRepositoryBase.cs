namespace TopFive.Application.Abstractions.Persistence;

public interface IRepositoryBase
{
    Task SaveAsync(CancellationToken ct = default);
}