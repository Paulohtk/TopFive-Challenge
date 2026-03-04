using Microsoft.Extensions.Options;
using TopFive.Application.Abstractions.Files;

namespace TopFive.Infrastructure.Files;

public sealed class CotacoesFileStore : ICotacoesFileStore
{
    private readonly string _root;

    public CotacoesFileStore(IOptions<CotacoesFileStoreOptions> opt)
    {
        // relativo ao working dir, mas pode ser absoluto no appsettings
        _root = Path.GetFullPath(opt.Value.Path);
    }

    public Task<bool> ExistsAsync(string fileName, CancellationToken ct)
        => Task.FromResult(File.Exists(Path.Combine(_root, fileName)));

    public Task<Stream> OpenReadAsync(string fileName, CancellationToken ct)
    {
        var path = Path.Combine(_root, fileName);
        Stream s = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult(s);
    }

    public Task<IReadOnlyList<string>> ListAsync(string searchPattern, CancellationToken ct)
    {
        if (!Directory.Exists(_root))
            return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());

        var files = Directory.GetFiles(_root, searchPattern)
            .Select(Path.GetFileName)
            .Where(x => x is not null)
            .Cast<string>()
            .OrderBy(x => x)
            .ToList();

        return Task.FromResult<IReadOnlyList<string>>(files);
    }
}