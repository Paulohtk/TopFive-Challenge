namespace TopFive.API.Contracts.ContaMaster;

public sealed class ContaMasterInfoDto
{
    public long Id { get; init; }
    public string NumeroConta { get; init; } = default!;
    public string Tipo { get; init; } = default!;
}
