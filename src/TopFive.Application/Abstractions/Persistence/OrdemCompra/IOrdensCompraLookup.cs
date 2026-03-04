namespace TopFive.Application.Abstractions.Persistence.OrdemCompra;

public interface IOrdensCompraLookup
{
    Task<long> GetOrdemIdAsync(long contaMasterId, string ticker, DateOnly dataExecucao, CancellationToken ct);
}