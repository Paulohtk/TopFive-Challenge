namespace TopFive.API.Contracts.Clientes.Responses;

public sealed record ContaGraficaResponse(long id, string numeroConta, string tipo, DateTime dataCriacao);
