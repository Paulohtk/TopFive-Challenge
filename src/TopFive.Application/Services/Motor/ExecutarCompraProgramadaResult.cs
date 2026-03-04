public sealed record OrdemCompraResult(
    string Ticker,
    int QuantidadeTotal,
    decimal PrecoUnitario,
    decimal ValorTotal,
    IReadOnlyList<OrdemCompraDetalheResult> Detalhes
);

public sealed record OrdemCompraDetalheResult(string Tipo, string Ticker, int Quantidade);

public sealed record DistribuicaoClienteResult(
    long ClienteId,
    string Nome,
    decimal ValorAporte,
    List<DistribuicaoAtivoResult> Ativos
);

public sealed record DistribuicaoAtivoResult(string Ticker, int Quantidade);

public sealed record ResiduoResult(string Ticker, int Quantidade);

internal static class DistribuicaoClienteResultExtensions
{
    public static void AddOrMerge(this List<DistribuicaoAtivoResult> list, string ticker, int qtd)
    {
        var idx = list.FindIndex(x => x.Ticker.Equals(ticker, StringComparison.OrdinalIgnoreCase));
        if (idx >= 0)
            list[idx] = list[idx] with { Quantidade = list[idx].Quantidade + qtd };
        else
            list.Add(new DistribuicaoAtivoResult(ticker, qtd));
    }
}