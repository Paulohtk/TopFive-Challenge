namespace TopFive.API.Contracts.Admin.Cesta.Response;

public sealed record CestaItemAtualResponse(
    string ticker,
    decimal percentual,
    decimal cotacaoAtual
);