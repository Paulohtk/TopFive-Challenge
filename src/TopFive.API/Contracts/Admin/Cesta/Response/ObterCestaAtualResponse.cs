namespace TopFive.API.Contracts.Admin.Cesta.Response;

public sealed record ObterCestaAtualResponse(
    long cestaId,
    string nome,
    bool ativa,
    DateTime dataCriacao,
    IReadOnlyList<CestaItemAtualResponse> itens
);
