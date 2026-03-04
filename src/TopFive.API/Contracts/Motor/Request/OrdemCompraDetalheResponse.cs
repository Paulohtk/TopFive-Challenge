namespace TopFive.API.Contracts.Motor.Request;

public sealed record OrdemCompraDetalheResponse(
    string Tipo,
    string Ticker,
    int Quantidade
);
