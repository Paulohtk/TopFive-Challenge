namespace TopFive.Application.Messages;

public sealed record IrDedoDuroMessage(
    string Tipo,
    long ClienteId,
    string Cpf,
    string Ticker,
    string TipoOperacao,
    int Quantidade,
    decimal PrecoUnitario,
    decimal ValorOperacao,
    decimal Aliquota,
    decimal ValorIR,
    DateTime DataOperacao
);