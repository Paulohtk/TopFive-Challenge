namespace TopFive.API.Contracts.Clientes.Responses;

public sealed record AlterarValorMensalResponse(
    long clienteId,
    decimal valorMensalAnterior,
    decimal valorMensalNovo,
    DateTime dataAlteracao,
    string mensagem
);