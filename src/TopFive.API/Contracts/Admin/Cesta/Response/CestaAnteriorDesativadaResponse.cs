namespace TopFive.API.Contracts.Admin.Cesta.Response;

public sealed record CestaAnteriorDesativadaResponse(
    long cestaId,
    string nome,
    DateTime dataDesativacao
);