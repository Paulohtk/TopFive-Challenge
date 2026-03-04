namespace TopFive.API.Contracts.Admin.Cesta.Response;

public sealed record CestaHistoricoResponse(
    long cestaId,
    string nome,
    bool ativa,
    DateTime dataCriacao,
    DateTime? dataDesativacao,
    IReadOnlyList<CestaItemResponse> itens
);