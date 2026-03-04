namespace TopFive.Application.Messages;

public sealed record IrVendaMessage(
    string Tipo,
    long ClienteId,
    string Cpf,
    string MesReferencia,
    decimal TotalVendasMes,
    decimal LucroLiquido,
    decimal Aliquota,
    decimal ValorIR,
    DateTime DataCalculo
);