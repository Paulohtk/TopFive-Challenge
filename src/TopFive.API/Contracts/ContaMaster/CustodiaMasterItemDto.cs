namespace TopFive.API.Contracts.ContaMaster;

public sealed class CustodiaMasterItemDto
{
    public string Ticker { get; init; } = default!;
    public int Quantidade { get; init; }
    public decimal PrecoMedio { get; init; }
    public decimal ValorAtual { get; init; }
    public string Origem { get; init; } = default!;
}