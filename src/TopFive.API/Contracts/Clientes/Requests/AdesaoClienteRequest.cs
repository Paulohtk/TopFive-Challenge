namespace TopFive.API.Contracts.Clientes.Requests;

public sealed record AdesaoClienteRequest(string nome, string cpf, string email, decimal valorMensal);
