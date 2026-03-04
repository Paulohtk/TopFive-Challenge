using TopFive.API.Contracts.Motor.Request;

namespace TopFive.API.Contracts.Motor.Response;

public sealed record OrdemCompraResponse(
    string Ticker,
    int QuantidadeTotal,
    decimal PrecoUnitario,
    decimal ValorTotal,
    IReadOnlyList<OrdemCompraDetalheResponse> Detalhes
);
