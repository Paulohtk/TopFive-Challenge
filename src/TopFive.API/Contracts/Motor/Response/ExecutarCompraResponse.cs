namespace TopFive.API.Contracts.Motor.Response;

public sealed record ExecutarCompraResponse(
    DateTime DataExecucao,
    int TotalClientes,
    decimal TotalConsolidado,
    IReadOnlyList<OrdemCompraResponse> OrdensCompra,
    IReadOnlyList<DistribuicaoResponse> Distribuicoes,
    IReadOnlyList<ResiduoResponse> ResiduosCustMaster,
    int EventosIRPublicados,
    string Mensagem
);
