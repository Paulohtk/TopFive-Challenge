namespace TopFive.Application.Errors;

public static class ErrorCodes
{
    public const string CLIENTE_CPF_DUPLICADO = "CLIENTE_CPF_DUPLICADO";
    public const string VALOR_MENSAL_INVALIDO = "VALOR_MENSAL_INVALIDO";
    public const string PERCENTUAIS_INVALIDOS = "PERCENTUAIS_INVALIDOS";
    public const string QUANTIDADE_ATIVOS_INVALIDA = "QUANTIDADE_ATIVOS_INVALIDA";
    public const string CLIENTE_JA_INATIVO = "CLIENTE_JA_INATIVO";
    public const string CLIENTE_NAO_ENCONTRADO = "CLIENTE_NAO_ENCONTRADO";
    public const string CESTA_NAO_ENCONTRADA = "CESTA_NAO_ENCONTRADA";
    public const string COTACAO_NAO_ENCONTRADA = "COTACAO_NAO_ENCONTRADA";
    public const string COMPRA_JA_EXECUTADA = "COMPRA_JA_EXECUTADA";
    public const string KAFKA_INDISPONIVEL = "KAFKA_INDISPONIVEL";
}