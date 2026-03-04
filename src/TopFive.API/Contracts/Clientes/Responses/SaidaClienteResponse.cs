namespace TopFive.API.Contracts.Clientes.Responses;

public sealed record SaidaClienteResponse(
    long clienteId,
    string nome,
    bool ativo,
    DateTime dataSaida,
    string mensagem
);
