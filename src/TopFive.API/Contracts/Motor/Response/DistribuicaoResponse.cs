namespace TopFive.API.Contracts.Motor.Response;

public sealed record DistribuicaoResponse(
    long ClienteId,
    string Nome,
    decimal ValorAporte,
    IReadOnlyList<DistribuicaoAtivoResponse> Ativos
);
