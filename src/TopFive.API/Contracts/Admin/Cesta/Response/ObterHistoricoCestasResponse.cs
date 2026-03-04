namespace TopFive.API.Contracts.Admin.Cesta.Response;

public sealed record ObterHistoricoCestasResponse(
    IReadOnlyList<CestaHistoricoResponse> cestas
);
