using TopFive.Application.Abstractions.Persistence.Cesta;
using TopFive.Application.Abstractions.Persistence.Cliente;
using TopFive.Application.Abstractions.Persistence.Cotacao;
using TopFive.Application.Errors;
using TopFive.Application.Exceptions;
using TopFive.Domain.Entities;

namespace TopFive.Application.Services;

public sealed class CestasService
{
    private readonly ICestasRepository _cestas;
    private readonly ICotacoesRepository _cotacoes;
    private readonly IClientesRepository _clientes;

    public CestasService(ICestasRepository cestas, ICotacoesRepository cotacoes, IClientesRepository clientes)
    {
        _cestas = cestas;
        _cotacoes = cotacoes;
        _clientes = clientes;
    }

    public async Task<CadastrarCestaResult> CadastrarOuAlterarAsync(
        string nome,
        IReadOnlyList<(string Ticker, decimal Percentual)> itens,
        CancellationToken ct)
    {
        // 1) valida quantidade
        if (itens.Count != 5)
            throw new BadRequestException(
                $"A cesta deve conter exatamente 5 ativos. Quantidade informada: {itens.Count}.",
                ErrorCodes.QUANTIDADE_ATIVOS_INVALIDA);

        // 2) valida soma 100 (com tolerância de centésimos)
        var soma = itens.Sum(i => i.Percentual);
        soma = decimal.Round(soma, 2);
        if (soma != 100.00m)
            throw new BadRequestException(
                $"A soma dos percentuais deve ser exatamente 100%. Soma atual: {soma}%.",
                ErrorCodes.PERCENTUAIS_INVALIDOS);

        // 3) valida tickers únicos
        var duplicados = itens.GroupBy(i => i.Ticker.Trim().ToUpperInvariant())
                              .Where(g => g.Count() > 1)
                              .Select(g => g.Key)
                              .ToList();
        if (duplicados.Count > 0)
            throw new BadRequestException(
                $"Ticker duplicado na cesta: {string.Join(", ", duplicados)}.",
                ErrorCodes.QUANTIDADE_ATIVOS_INVALIDA); // não existe código específico, então reaproveita o mais próximo
        // (se quiser, dá pra criar TICKER_DUPLICADO mas você pediu seguir tabela)

        var agora = DateTime.UtcNow;

        // cesta ativa atual (se existir)
        var atual = await _cestas.GetAtivaAsync(ct);

        // cria nova cesta
        var nova = new CestasRecomendacao
        {
            Nome = nome,
            Ativa = true,
            DataCriacao = agora,
            DataDesativacao = null,
            ItensCesta = itens.Select(i => new ItensCesta
            {
                Ticker = i.Ticker.Trim().ToUpperInvariant(),
                Percentual = decimal.Round(i.Percentual, 2)
            }).ToList()
        };

        // caso 1: primeira cesta
        if (atual is null)
        {
            await _cestas.AddAsync(nova, ct);
            await _cestas.SaveAsync(ct);

            return CadastrarCestaResult.Primeira(nova);
        }

        // caso 2: troca de cesta
        atual.Ativa = false;
        atual.DataDesativacao = agora;

        await _cestas.AddAsync(nova, ct);
        await _cestas.SaveAsync(ct);

        var ativosAntigos = atual.ItensCesta.Select(x => x.Ticker).Distinct().ToHashSet(StringComparer.OrdinalIgnoreCase);
        var ativosNovos = nova.ItensCesta.Select(x => x.Ticker).Distinct().ToHashSet(StringComparer.OrdinalIgnoreCase);

        var removidos = ativosAntigos.Except(ativosNovos, StringComparer.OrdinalIgnoreCase).ToList();
        var adicionados = ativosNovos.Except(ativosAntigos, StringComparer.OrdinalIgnoreCase).ToList();

        var totalClientesAtivos = await _clientes.CountAtivosAsync(ct);

        // pelo contrato: rebalanceamentoDisparado true quando teve troca
        // (disparo real virá depois quando implementarmos o motor)
        return CadastrarCestaResult.Alterada(
            nova,
            atual,
            removidos,
            adicionados,
            totalClientesAtivos
        );
    }

    public async Task<CestaAtualResult> ObterAtualAsync(CancellationToken ct)
    {
        var atual = await _cestas.GetAtivaAsync(ct);
        if (atual is null)
            throw new NotFoundException("Nenhuma cesta ativa encontrada.", ErrorCodes.CESTA_NAO_ENCONTRADA);

        // para cada ticker, traz o último fechamento
        var itens = new List<CestaItemAtual>();
        foreach (var i in atual.ItensCesta.OrderByDescending(x => x.Percentual))
        {
            var cot = await _cotacoes.GetUltimoFechamentoAsync(i.Ticker, ct);
            if (cot is null)
                throw new NotFoundException("Arquivo COTAHIST nao encontrado para a data.", ErrorCodes.COTACAO_NAO_ENCONTRADA);

            itens.Add(new CestaItemAtual(i.Ticker, i.Percentual, cot.Value));
        }

        return new CestaAtualResult(atual, itens);
    }

    public async Task<List<CestasRecomendacao>> ObterHistoricoAsync(CancellationToken ct)
        => await _cestas.GetHistoricoAsync(ct);
}

// results (Application-only)
public sealed record CadastrarCestaResult(
    CestasRecomendacao Nova,
    bool RebalanceamentoDisparado,
    CestasRecomendacao? CestaAnterior = null,
    IReadOnlyList<string>? Removidos = null,
    IReadOnlyList<string>? Adicionados = null,
    int TotalClientesAtivos = 0
)
{
    public static CadastrarCestaResult Primeira(CestasRecomendacao nova)
        => new(nova, false);

    public static CadastrarCestaResult Alterada(
        CestasRecomendacao nova,
        CestasRecomendacao anterior,
        IReadOnlyList<string> removidos,
        IReadOnlyList<string> adicionados,
        int totalClientesAtivos
    ) => new(nova, true, anterior, removidos, adicionados, totalClientesAtivos);
}

public sealed record CestaAtualResult(CestasRecomendacao Cesta, IReadOnlyList<CestaItemAtual> Itens);
public sealed record CestaItemAtual(string Ticker, decimal Percentual, decimal CotacaoAtual);