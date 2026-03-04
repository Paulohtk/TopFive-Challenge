using Microsoft.EntityFrameworkCore;
using TopFive.Application.Abstractions.Persistence;
using TopFive.Application.Abstractions.Persistence.Cotacao;
using TopFive.Domain.Entities;

namespace TopFive.Infrastructure.Persistence.Repositories.Cotacao;

public sealed class CotacoesRepository : RepositoryBase, ICotacoesRepository
{
    public CotacoesRepository(AppDbContext db) : base(db) { }

    public async Task<decimal?> GetUltimoFechamentoAsync(string ticker, CancellationToken ct)
    {
        var q = await Db.Cotacoes
            .Where(x => x.Ticker == ticker)
            .OrderByDescending(x => x.DataPregao)
            .Select(x => (decimal?)x.PrecoFechamento)
            .FirstOrDefaultAsync(ct);

        return q;
    }

    public Task<bool> ExistsAsync(string ticker, DateOnly dataPregao, CancellationToken ct)
    {
        var dt = dataPregao.ToDateTime(TimeOnly.MinValue);
        return Db.Cotacoes.AnyAsync(x => x.Ticker == ticker && x.DataPregao == dt, ct);
    }

    public Task AddAsync(
        string ticker,
        DateOnly dataPregao,
        decimal precoAbertura,
        decimal precoFechamento,
        decimal precoMaximo,
        decimal precoMinimo,
        CancellationToken ct)
    {
        var dt = dataPregao.ToDateTime(TimeOnly.MinValue);

        Db.Cotacoes.Add(new Cotacoes
        {
            Ticker = ticker,
            DataPregao = dt,
            PrecoAbertura = precoAbertura,
            PrecoFechamento = precoFechamento,
            PrecoMaximo = precoMaximo,
            PrecoMinimo = precoMinimo
        });

        return Task.CompletedTask;
    }


}