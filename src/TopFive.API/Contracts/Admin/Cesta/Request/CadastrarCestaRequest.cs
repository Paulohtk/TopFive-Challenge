namespace TopFive.API.Contracts.Admin.Cesta.Request;

public sealed record CadastrarCestaRequest(
    string nome,
    IReadOnlyList<CestaItemRequest> itens
);
