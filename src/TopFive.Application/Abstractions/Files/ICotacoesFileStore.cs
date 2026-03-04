namespace TopFive.Application.Abstractions.Files;

public interface ICotacoesFileStore
{
    Task<bool> ExistsAsync(string fileName, CancellationToken ct);
    Task<Stream> OpenReadAsync(string fileName, CancellationToken ct);
    Task<IReadOnlyList<string>> ListAsync(string searchPattern, CancellationToken ct);
}