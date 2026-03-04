using TopFive.Domain.Entities;
using TopFive.Domain.Enums;

namespace TopFive.Application.Abstractions.Persistence.Rebalanceamento;

public interface IRebalanceamentosRepository : IRepositoryBase
{
    Task AddAsync(Rebalanceamentos r, CancellationToken ct = default);

    /// <summary>
    /// Evita rodar rebalanceamento de mudança de cesta repetidamente.
    /// Considera aplicado se houver qualquer rebalanceamento MUDANCA_CESTA >= dataCriacaoDaCestaAtiva.
    /// </summary>
    Task<bool> ExistsMudancaCestaAplicadaAsync(DateTime dataCriacaoCestaAtivaUtc, CancellationToken ct = default);

    /// <summary>
    /// Soma das vendas no mês para IR (RN-057/058/059).
    /// </summary>
    Task<decimal> SumVendasMesAsync(long clienteId, int ano, int mes, CancellationToken ct = default);
}