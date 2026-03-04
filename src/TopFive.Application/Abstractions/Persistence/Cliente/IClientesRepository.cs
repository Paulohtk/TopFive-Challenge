using TopFive.Domain.Entities;

namespace TopFive.Application.Abstractions.Persistence.Cliente;

public interface IClientesRepository : IRepositoryBase
{
    Task<bool> CpfExisteAsync(string cpf, CancellationToken ct = default);

    Task<Clientes?> GetByIdAsync(long id, CancellationToken ct = default);

    Task<(Clientes cliente, ContasGraficas contaFilhote)> AderirAsync(
        string nome, string cpf, string email, decimal valorMensal, DateTime agora, CancellationToken ct = default);

    Task<int> CountAtivosAsync(CancellationToken ct);

    Task<IReadOnlyList<(long ClienteId, string Nome, string CPF, decimal ValorMensal, long ContaFilhoteId)>>
        ListAtivosComContaFilhoteAsync(CancellationToken ct = default);
}