namespace TopFive.API.Contracts.Admin.Cesta.Request;

public sealed record CestaItemRequest(
    string ticker,
    decimal percentual
);