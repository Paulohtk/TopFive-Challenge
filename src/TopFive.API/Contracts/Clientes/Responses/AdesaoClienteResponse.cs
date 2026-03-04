namespace TopFive.API.Contracts.Clientes.Responses;

public sealed record AdesaoClienteResponse(
    long clienteId,
    string nome,
    string cpf,
    string email,
    decimal valorMensal,
    bool ativo,
    DateTime dataAdesao,
    ContaGraficaResponse contaGrafica
);
