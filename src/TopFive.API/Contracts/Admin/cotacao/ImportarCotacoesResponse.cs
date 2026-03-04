namespace TopFive.API.Contracts.Admin.cotacao
{
    public sealed record ImportarCotacoesResponse(
        DateOnly? DataReferencia,
        int ArquivosProcessados,
        int LinhasDetalheLidas,
        int CotacoesInseridas,
        int CotacoesIgnoradasDuplicadas,
        string Mensagem
    );
}
