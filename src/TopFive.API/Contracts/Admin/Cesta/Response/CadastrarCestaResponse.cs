namespace TopFive.API.Contracts.Admin.Cesta.Response;

public sealed record CadastrarCestaResponse(
    long cestaId,
    string nome,
    bool ativa,
    DateTime dataCriacao,
    IReadOnlyList<CestaItemResponse> itens,
    bool rebalanceamentoDisparado,
    string mensagem,
    CestaAnteriorDesativadaResponse? cestaAnteriorDesativada = null,
    IReadOnlyList<string>? ativosRemovidos = null,
    IReadOnlyList<string>? ativosAdicionados = null
);
