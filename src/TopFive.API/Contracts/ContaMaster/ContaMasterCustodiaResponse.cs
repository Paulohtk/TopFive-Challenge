namespace TopFive.API.Contracts.ContaMaster;

public sealed class ContaMasterCustodiaResponse
{
    public ContaMasterInfoDto ContaMaster { get; init; } = default!;
    public IReadOnlyList<CustodiaMasterItemDto> Custodia { get; init; } = Array.Empty<CustodiaMasterItemDto>();
    public decimal ValorTotalResiduo { get; init; }
}
