using TopFive.Application.Abstractions.Persistence.ContasGrafica;
using TopFive.Application.Abstractions.Persistence.Cotacao;
using TopFive.Application.Abstractions.Persistence.Custodia;
using TopFive.Domain.Enums;

namespace TopFive.Application.Services;

public sealed class ContaMasterService
{
    private readonly IContasGraficasRepository _contas;
    private readonly ICustodiasRepository _custodias;
    private readonly ICotacoesRepository _cotacoes;

    public ContaMasterService(
        IContasGraficasRepository contas,
        ICustodiasRepository custodias,
        ICotacoesRepository cotacoes)
    {
        _contas = contas;
        _custodias = custodias;
        _cotacoes = cotacoes;
    }

    public async Task<ConsultarCustodiaMasterResult> ConsultarCustodiaAsync(CancellationToken ct)
    {
        var master = await _contas.EnsureMasterAsync(ct);
        var posicoes = await _custodias.ListByContaAsync(master.Id, ct);

        var itens = new List<CustodiaMasterItemResult>(posicoes.Count);
        decimal totalResiduo = 0m;

        foreach (var p in posicoes)
        {
            var valorAtual = await _cotacoes.GetUltimoFechamentoAsync(p.Ticker, ct) ?? 0m;
            totalResiduo += valorAtual * p.Quantidade;

            // ✅ Campo "origem" não existe no ERD, então é derivado
            var origem = $"Residuo distribuicao {p.DataUltimaAtualizacao:yyyy-MM-dd}";

            itens.Add(new CustodiaMasterItemResult(
                Ticker: p.Ticker,
                Quantidade: p.Quantidade,
                PrecoMedio: p.PrecoMedio,
                ValorAtual: valorAtual,
                Origem: origem
            ));
        }

        return new ConsultarCustodiaMasterResult(
            ContaMaster: new ContaMasterResult(master.Id, master.NumeroConta, TipoContaGrafica.MASTER.ToString()),
            Custodia: itens,
            ValorTotalResiduo: totalResiduo
        );
    }
}

public sealed record ConsultarCustodiaMasterResult(
    ContaMasterResult ContaMaster,
    IReadOnlyList<CustodiaMasterItemResult> Custodia,
    decimal ValorTotalResiduo
);

public sealed record ContaMasterResult(long Id, string NumeroConta, string Tipo);

public sealed record CustodiaMasterItemResult(
    string Ticker,
    int Quantidade,
    decimal PrecoMedio,
    decimal ValorAtual,
    string Origem
);