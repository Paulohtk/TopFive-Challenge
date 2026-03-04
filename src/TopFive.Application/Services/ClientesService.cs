using TopFive.Application.Abstractions.Persistence.Cliente;
using TopFive.Application.Errors;
using TopFive.Application.Exceptions;
using TopFive.Domain.Entities;

namespace TopFive.Application.Services;

public sealed class ClientesService
{
    private const decimal VALOR_MENSAL_MINIMO = 100m;
    private readonly IClientesRepository _repo;

    public ClientesService(IClientesRepository repo) => _repo = repo;

    public async Task<(Clientes cliente, ContasGraficas contaFilhote)> AderirAsync(
        string nome, string cpf, string email, decimal valorMensal, CancellationToken ct = default)
    {
        if (valorMensal < VALOR_MENSAL_MINIMO)
            throw new BadRequestException("O valor mensal minimo e de R$ 100,00.", ErrorCodes.VALOR_MENSAL_INVALIDO);

        if (await _repo.CpfExisteAsync(cpf, ct))
            throw new BadRequestException("CPF ja cadastrado no sistema.", ErrorCodes.CLIENTE_CPF_DUPLICADO);

        var agora = DateTime.UtcNow;

        // ✅ atomicidade garantida na infra
        return await _repo.AderirAsync(nome, cpf, email, valorMensal, agora, ct);
    }

    public async Task<Clientes> SairAsync(long clienteId, CancellationToken ct = default)
    {
        var cliente = await _repo.GetByIdAsync(clienteId, ct);
        if (cliente is null)
            throw new NotFoundException("Cliente nao encontrado.", ErrorCodes.CLIENTE_NAO_ENCONTRADO);

        if (!cliente.Ativo)
            throw new BadRequestException("Cliente ja havia saido do produto.", ErrorCodes.CLIENTE_JA_INATIVO);

        cliente.Ativo = false;
        await _repo.SaveAsync(ct);

        return cliente;
    }

    public async Task<(Clientes cliente, decimal anterior)> AlterarValorMensalAsync(
        long clienteId, decimal novoValorMensal, CancellationToken ct = default)
    {
        if (novoValorMensal < VALOR_MENSAL_MINIMO)
            throw new BadRequestException("O valor mensal minimo e de R$ 100,00.", ErrorCodes.VALOR_MENSAL_INVALIDO);

        var cliente = await _repo.GetByIdAsync(clienteId, ct);
        if (cliente is null)
            throw new NotFoundException("Cliente nao encontrado.", ErrorCodes.CLIENTE_NAO_ENCONTRADO);

        if (!cliente.Ativo)
        {
            throw new BadRequestException("Cliente ja havia saido do produto.", ErrorCodes.CLIENTE_JA_INATIVO);
        }

        var anterior = cliente.ValorMensal;
        cliente.ValorMensal = novoValorMensal;

        await _repo.SaveAsync(ct);

        return (cliente, anterior);
    }
}