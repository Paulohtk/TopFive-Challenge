namespace TopFive.Application.Abstractions.Persistence.Cotacao;

public interface ICotacoesRepository : IRepositoryBase
{
    Task<decimal?> GetUltimoFechamentoAsync(string ticker, CancellationToken ct);
    Task<bool> ExistsAsync(string ticker, DateOnly dataPregao, CancellationToken ct);

    Task AddAsync(
        string ticker,
        DateOnly dataPregao,
        decimal precoAbertura,
        decimal precoFechamento,
        decimal precoMaximo,
        decimal precoMinimo,
        CancellationToken ct);
}