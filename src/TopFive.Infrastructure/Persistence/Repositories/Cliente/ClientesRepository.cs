using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using TopFive.Application.Abstractions.Persistence.Cliente;
using TopFive.Application.Errors;
using TopFive.Application.Exceptions;
using TopFive.Domain.Entities;
using TopFive.Domain.Enums;

namespace TopFive.Infrastructure.Persistence.Repositories.Cliente;

public sealed class ClientesRepository : RepositoryBase, IClientesRepository
{
    private const int MYSQL_DUPLICATE_ENTRY = 1062;

    public ClientesRepository(AppDbContext db) : base(db) { }

    public Task<bool> CpfExisteAsync(string cpf, CancellationToken ct = default)
        => Db.Clientes.AnyAsync(c => c.CPF == cpf, ct);

    public Task<Clientes?> GetByIdAsync(long id, CancellationToken ct = default)
        => Db.Clientes.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task SaveAsync(CancellationToken ct = default)
        => Db.SaveChangesAsync(ct);

    private static bool IsDuplicateCpf(DbUpdateException ex)
    {
        if (ex.InnerException is not MySqlException mysqlEx)
            return false;

        if (mysqlEx.Number != MYSQL_DUPLICATE_ENTRY)
            return false;

        //usando indice para padronizar.
        var msg = mysqlEx.Message ?? string.Empty;
        return msg.Contains("UX_Clientes_CPF", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<(Clientes cliente, ContasGraficas contaFilhote)> AderirAsync(
        string nome, string cpf, string email, decimal valorMensal, DateTime agora, CancellationToken ct = default)
    {
        await using var tx = await Db.Database.BeginTransactionAsync(ct);

        try
        {
            var cliente = new Clientes
            {
                Nome = nome,
                CPF = cpf,
                Email = email,
                ValorMensal = valorMensal,
                Ativo = true,
                DataAdesao = agora
            };

            Db.Clientes.Add(cliente);
            await Db.SaveChangesAsync(ct);

            var numeroConta = $"FLH-{cliente.Id.ToString().PadLeft(6, '0')}";

            var contaFilhote = new ContasGraficas
            {
                ClienteId = cliente.Id,
                NumeroConta = numeroConta,
                Tipo = TipoContaGrafica.FILHOTE,
                DataCriacao = agora
            };

            Db.ContasGraficas.Add(contaFilhote);
            await Db.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
            return (cliente, contaFilhote);
        }
        catch (DbUpdateException ex) when (IsDuplicateCpf(ex))
        {
            await tx.RollbackAsync(ct);
            throw new BadRequestException("CPF ja cadastrado no sistema.", ErrorCodes.CLIENTE_CPF_DUPLICADO);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public Task<int> CountAtivosAsync(CancellationToken ct)
       => Db.Clientes.CountAsync(c => c.Ativo, ct);



    public async Task<IReadOnlyList<(long ClienteId, string Nome, string CPF, decimal ValorMensal, long ContaFilhoteId)>>
        ListAtivosComContaFilhoteAsync(CancellationToken ct = default)
    {
        var rows = await Db.Clientes
            .AsNoTracking()
            .Where(c => c.Ativo && c.ContaGraficaFilhote != null)
            .OrderBy(c => c.Id)
            .Select(c => new
            {
                ClienteId = c.Id,
                c.Nome,
                c.CPF,
                c.ValorMensal,
                ContaFilhoteId = c.ContaGraficaFilhote!.Id
            })
            .ToListAsync(ct);

        return rows
            .Select(x => (x.ClienteId, x.Nome, x.CPF, x.ValorMensal, x.ContaFilhoteId))
            .ToList();
    }
}