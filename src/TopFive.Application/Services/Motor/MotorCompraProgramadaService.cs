using System.Text.Json;
using TopFive.Application.Abstractions.Messaging;
using TopFive.Application.Abstractions.Motor;
using TopFive.Application.Abstractions.Persistence.Cesta;
using TopFive.Application.Abstractions.Persistence.Cliente;
using TopFive.Application.Abstractions.Persistence.ContasGrafica;
using TopFive.Application.Abstractions.Persistence.Cotacao;
using TopFive.Application.Abstractions.Persistence.Custodia;
using TopFive.Application.Abstractions.Persistence.Distribuicao;
using TopFive.Application.Abstractions.Persistence.EventosIr;
using TopFive.Application.Abstractions.Persistence.OrdemCompra;
using TopFive.Application.Errors;
using TopFive.Application.Exceptions;
using TopFive.Application.Messages;
using TopFive.Domain.Entities;
using TopFive.Domain.Enums;

namespace TopFive.Application.Services;

public sealed class MotorCompraProgramadaService : IMotorCompraProgramadaService
{
    private const decimal ALIQUOTA_DEDO_DURO = 0.00005m; // RN-053 (0,005%)

    private readonly IClientesRepository _clientes;
    private readonly ICestasRepository _cestas;
    private readonly ICotacoesRepository _cotacoes;
    private readonly IContasGraficasRepository _contas;
    private readonly ICustodiasRepository _custodias;
    private readonly IOrdensCompraRepository _ordens;
    private readonly IDistribuicoesRepository _distribuicoes;
    private readonly IEventosIrRepository _eventosIr;
    private readonly IIrEventsPublisher _irPublisher;

    public MotorCompraProgramadaService(
        IClientesRepository clientes,
        ICestasRepository cestas,
        ICotacoesRepository cotacoes,
        IContasGraficasRepository contas,
        ICustodiasRepository custodias,
        IOrdensCompraRepository ordens,
        IDistribuicoesRepository distribuicoes,
        IEventosIrRepository eventosIr,
        IIrEventsPublisher irPublisher)
    {
        _clientes = clientes;
        _cestas = cestas;
        _cotacoes = cotacoes;
        _contas = contas;
        _custodias = custodias;
        _ordens = ordens;
        _distribuicoes = distribuicoes;
        _eventosIr = eventosIr;
        _irPublisher = irPublisher;
    }

    public async Task<ExecutarCompraResult> ExecutarCompraAsync(DateOnly dataReferencia, bool modoWorker, CancellationToken ct)
    {
        // ✅ Prova de execução / idempotência: se existe ordem no dia, não roda de novo
        if (await _ordens.ExistsByDataExecucaoAsync(dataReferencia, ct))
            throw new ConflictException("Compra ja foi executada para esta data.", ErrorCodes.COMPRA_JA_EXECUTADA);

        var agoraUtc = DateTime.UtcNow;

        // ✅ garante master
        var contaMaster = await _contas.EnsureMasterAsync(ct);

        // ✅ precisa de cesta ativa
        var cesta = await _cestas.GetAtivaAsync(ct);
        if (cesta is null)
            throw new NotFoundException("Nenhuma cesta ativa encontrada.", ErrorCodes.CESTA_NAO_ENCONTRADA);

        // ✅ clientes ativos com conta filhote
        var ativos = await _clientes.ListAtivosComContaFilhoteAsync(ct);
        if (ativos.Count == 0)
        {
            return new ExecutarCompraResult(
                DataExecucao: agoraUtc,
                TotalClientes: 0,
                TotalConsolidado: 0m,
                OrdensCompra: Array.Empty<OrdemCompraResult>(),
                Distribuicoes: Array.Empty<DistribuicaoClienteResult>(),
                ResiduosCustMaster: Array.Empty<ResiduoResult>(),
                EventosIRPublicados: 0,
                Mensagem: "Nao ha clientes ativos para executar compra."
            );
        }

        // RN-023/RN-025: 1/3 por data
        var aportes = ativos.Select(a => new AporteCliente(
            ClienteId: a.ClienteId,
            Nome: a.Nome,
            CPF: a.CPF,
            ContaFilhoteId: a.ContaFilhoteId,
            ValorAporte: decimal.Round(a.ValorMensal / 3m, 2)
        )).ToList();

        var totalConsolidado = aportes.Sum(x => x.ValorAporte);
        if (totalConsolidado <= 0m)
        {
            return new ExecutarCompraResult(
                DataExecucao: agoraUtc,
                TotalClientes: ativos.Count,
                TotalConsolidado: 0m,
                OrdensCompra: Array.Empty<OrdemCompraResult>(),
                Distribuicoes: Array.Empty<DistribuicaoClienteResult>(),
                ResiduosCustMaster: Array.Empty<ResiduoResult>(),
                EventosIRPublicados: 0,
                Mensagem: "Total consolidado zerado. Nenhuma ordem gerada."
            );
        }

        // Cache de saldo master por ticker (somente leitura; atualizações serão feitas via GetByContaAndTickerAsync)
        var custodiasMasterNoTracking = await _custodias.ListByContaAsync(contaMaster.Id, ct);
        var saldoMasterQtdPorTicker = custodiasMasterNoTracking.ToDictionary(
            x => x.Ticker.ToUpperInvariant(),
            x => x.Quantidade,
            StringComparer.OrdinalIgnoreCase
        );

        // 1) Gerar OrdensCompra (RN-026..033)
        var ordensCriadas = new List<OrdensCompra>();

        foreach (var item in cesta.ItensCesta.OrderByDescending(x => x.Percentual))
        {
            var tickerBase = item.Ticker.Trim().ToUpperInvariant();

            // RN-027: fechamento último pregão
            var precoBase = await _cotacoes.GetUltimoFechamentoAsync(tickerBase, ct);
            if (precoBase is null)
                throw new NotFoundException("Arquivo COTAHIST nao encontrado para a data.", ErrorCodes.COTACAO_NAO_ENCONTRADA);

            var valorParaAtivo = totalConsolidado * (item.Percentual / 100m);

            // RN-028 truncar
            var qtdSemSaldo = (int)Math.Floor(valorParaAtivo / precoBase.Value);

            // RN-029/030: desconta saldo master anterior
            var saldoMasterAnterior = saldoMasterQtdPorTicker.TryGetValue(tickerBase, out var q) ? q : 0;
            var qtdComprar = Math.Max(0, qtdSemSaldo - saldoMasterAnterior);

            // RN-031..033: lote/fracionário
            var qtdLote = (qtdComprar / 100) * 100;
            var qtdFrac = qtdComprar % 100;

            if (qtdLote > 0)
            {
                ordensCriadas.Add(new OrdensCompra
                {
                    ContaMasterId = contaMaster.Id,
                    Ticker = tickerBase,
                    Quantidade = qtdLote,
                    PrecoUnitario = precoBase.Value,
                    TipoMercado = TipoMercado.LOTE,
                    DataExecucao = dataReferencia.ToDateTime(TimeOnly.MinValue)
                });
            }

            if (qtdFrac > 0)
            {
                var tickerF = tickerBase + "F";
                var precoFrac = await _cotacoes.GetUltimoFechamentoAsync(tickerF, ct) ?? precoBase.Value;

                ordensCriadas.Add(new OrdensCompra
                {
                    ContaMasterId = contaMaster.Id,
                    Ticker = tickerF,
                    Quantidade = qtdFrac,
                    PrecoUnitario = precoFrac,
                    TipoMercado = TipoMercado.FRACIONARIO,
                    DataExecucao = dataReferencia.ToDateTime(TimeOnly.MinValue)
                });
            }
        }

        foreach (var o in ordensCriadas)
            await _ordens.AddAsync(o, ct);

        await _ordens.SaveAsync(ct);

        // 2) Distribuir por ORDEM do dia
        var ordensDoDia = await _ordens.ListByContaEDataAsync(contaMaster.Id, dataReferencia, ct);

        // retorno por cliente
        var distribuicoesPorCliente = aportes.ToDictionary(
            x => x.ClienteId,
            x => new DistribuicaoClienteResult(
                ClienteId: x.ClienteId,
                Nome: x.Nome,
                ValorAporte: x.ValorAporte,
                Ativos: new List<DistribuicaoAtivoResult>()
            )
        );

        // cache de custódias filhotes (apenas leitura) pra montar resposta e reduzir calls,
        // mas para UPDATE/INSERT sempre buscamos via GetByContaAndTickerAsync (trackeado)
        var filhotesNoTracking = new Dictionary<long, IReadOnlyList<Custodias>>();
        foreach (var c in aportes)
            filhotesNoTracking[c.ClienteId] = await _custodias.ListByContaAsync(c.ContaFilhoteId, ct);

        var eventosPublicados = 0;

        foreach (var ordem in ordensDoDia)
        {
            // ordem pode ser PETR4 ou PETR4F, mas custódia é sempre ticker base
            var tickerBase = RemoverSufixoFSeTiver(ordem.Ticker);

            // total disponível = compra + saldo master anterior (ticker base)
            var saldoMasterAnterior = saldoMasterQtdPorTicker.TryGetValue(tickerBase, out var q) ? q : 0;
            var totalDisponivel = ordem.Quantidade + saldoMasterAnterior;
            if (totalDisponivel <= 0) continue;

            var totalDistribuido = 0;

            foreach (var cliente in aportes)
            {
                // RN-034/035/036
                var proporcao = cliente.ValorAporte / totalConsolidado;
                var qtdCliente = (int)Math.Floor(totalDisponivel * proporcao);
                if (qtdCliente <= 0) continue;

                totalDistribuido += qtdCliente;

                // ✅ custódia filhote TRACKING (pra atualizar)
                var custodiaFilhote = await _custodias.GetByContaAndTickerAsync(cliente.ContaFilhoteId, tickerBase, ct);
                if (custodiaFilhote is null)
                {
                    custodiaFilhote = new Custodias
                    {
                        ContaGraficaId = cliente.ContaFilhoteId,
                        Ticker = tickerBase,
                        Quantidade = 0,
                        PrecoMedio = 0m,
                        DataUltimaAtualizacao = DateTime.UtcNow
                    };
                    await _custodias.AddAsync(custodiaFilhote, ct);
                    await _custodias.SaveAsync(ct);

                }

                // RN-041..044 (PM só compra)
                var qtdAnterior = custodiaFilhote.Quantidade;
                var pmAnterior = custodiaFilhote.PrecoMedio;

                var qtdNova = qtdCliente;
                var precoNova = ordem.PrecoUnitario;

                custodiaFilhote.PrecoMedio = CalcularPrecoMedio(qtdAnterior, pmAnterior, qtdNova, precoNova);
                custodiaFilhote.Quantidade += qtdNova;
                custodiaFilhote.DataUltimaAtualizacao = DateTime.UtcNow;

               
                await _custodias.UpdateAsync(custodiaFilhote, ct);

                // distribuição vinculada à ordem e à custódia filhote
                var dist = new Distribuicoes
                {
                    OrdemCompraId = ordem.Id,
                    CustodiaFilhote = custodiaFilhote, // ✅ deixa EF resolver o FK mesmo se Id ainda não existia
                    Ticker = tickerBase,
                    Quantidade = qtdNova,
                    PrecoUnitario = precoNova,
                    DataDistribuicao = dataReferencia.ToDateTime(TimeOnly.MinValue)
                };
                await _distribuicoes.AddAsync(dist, ct);

                // retorno
                distribuicoesPorCliente[cliente.ClienteId].Ativos.AddOrMerge(tickerBase, qtdNova);

                // RN-053..056: IR dedo-duro por operação distribuída
                var valorOperacao = qtdNova * precoNova;
                var valorIr = decimal.Round(valorOperacao * ALIQUOTA_DEDO_DURO, 2, MidpointRounding.ToZero);

                var evento = new EventosIR
                {
                    ClienteId = cliente.ClienteId,
                    Tipo = TipoEventoIr.DEDO_DURO,
                    ValorBase = valorOperacao,
                    ValorIR = valorIr,
                    PublicadoKafka = false,
                    DataEvento = DateTime.UtcNow
                };
                await _eventosIr.AddAsync(evento, ct);
                await _eventosIr.SaveAsync(ct);

                var msg = new IrDedoDuroMessage(
                    Tipo: "IR_DEDO_DURO",
                    ClienteId: cliente.ClienteId,
                    Cpf: cliente.CPF,
                    Ticker: tickerBase,
                    TipoOperacao: "COMPRA",
                    Quantidade: qtdNova,
                    PrecoUnitario: precoNova,
                    ValorOperacao: valorOperacao,
                    Aliquota: ALIQUOTA_DEDO_DURO,
                    ValorIR: valorIr,
                    DataOperacao: dataReferencia.ToDateTime(new TimeOnly(10, 0))
                );

                try
                {
                    await _irPublisher.PublishIrDedoDuroAsync(msg, ct);
                    await _eventosIr.MarkPublicadoAsync(evento.Id, ct);
                    await _eventosIr.SaveAsync(ct);
                    eventosPublicados++;
                }
                catch
                {
                    throw new InternalServerException("Erro ao publicar IR dedo-duro no Kafka.", ErrorCodes.KAFKA_INDISPONIVEL);
                }
            }

            // RN-039/040: resíduos vão pra master
            var residuoFinal = totalDisponivel - totalDistribuido;

            // ✅ atualiza master TRACKING
            var custodiaMaster = await _custodias.GetByContaAndTickerAsync(contaMaster.Id, tickerBase, ct);
            if (custodiaMaster is null)
            {
                if (residuoFinal > 0)
                {
                    custodiaMaster = new Custodias
                    {
                        ContaGraficaId = contaMaster.Id,
                        Ticker = tickerBase,
                        Quantidade = residuoFinal,
                        PrecoMedio = 0m,
                        DataUltimaAtualizacao = DateTime.UtcNow
                    };
                    await _custodias.AddAsync(custodiaMaster, ct);
                }
            }
            else
            {
                custodiaMaster.Quantidade = residuoFinal;
                custodiaMaster.DataUltimaAtualizacao = DateTime.UtcNow;
                await _custodias.UpdateAsync(custodiaMaster, ct);
            }

            // mantém o cache de quantidade pra próxima ordem do mesmo ticker base
            saldoMasterQtdPorTicker[tickerBase] = Math.Max(0, residuoFinal);
        }

        await _distribuicoes.SaveAsync(ct);
        await _custodias.SaveAsync(ct);

        // Recarrega resíduos master pra resposta (no-tracking e ordenado)
        var masterFinal = await _custodias.ListByContaAsync(contaMaster.Id, ct);

        var residuosResp = masterFinal
            .Where(x => x.Quantidade > 0)
            .OrderBy(x => x.Ticker)
            .Select(x => new ResiduoResult(x.Ticker, x.Quantidade))
            .ToList();

        var ordensResp = ordensDoDia
            .OrderBy(o => o.Ticker)
            .Select(o => new OrdemCompraResult(
                Ticker: RemoverSufixoFSeTiver(o.Ticker),
                QuantidadeTotal: o.Quantidade,
                PrecoUnitario: o.PrecoUnitario,
                ValorTotal: o.Quantidade * o.PrecoUnitario,
                Detalhes: new[]
                {
                    new OrdemCompraDetalheResult(
                        Tipo: o.TipoMercado == TipoMercado.FRACIONARIO ? "FRACIONARIO" : "LOTE",
                        Ticker: o.Ticker,
                        Quantidade: o.Quantidade)
                }
            ))
            .ToList();

        var distResp = distribuicoesPorCliente.Values
            .Where(x => x.Ativos.Count > 0)
            .Select(x => new DistribuicaoClienteResult(x.ClienteId, x.Nome, x.ValorAporte, x.Ativos))
            .ToList();

        return new ExecutarCompraResult(
            DataExecucao: agoraUtc,
            TotalClientes: ativos.Count,
            TotalConsolidado: totalConsolidado,
            OrdensCompra: ordensResp,
            Distribuicoes: distResp,
            ResiduosCustMaster: residuosResp,
            EventosIRPublicados: eventosPublicados,
            Mensagem: $"Compra programada executada com sucesso para {ativos.Count} clientes."
        );
    }

    private static string RemoverSufixoFSeTiver(string ticker)
        => ticker.EndsWith("F", StringComparison.OrdinalIgnoreCase) ? ticker[..^1] : ticker;

    private static decimal CalcularPrecoMedio(int qtdAnterior, decimal pmAnterior, int qtdNova, decimal precoNova)
    {
        if (qtdAnterior <= 0) return precoNova;

        var total = (qtdAnterior * pmAnterior) + (qtdNova * precoNova);
        var qtd = qtdAnterior + qtdNova;

        return decimal.Round(total / qtd, 4);
    }

    private sealed record AporteCliente(long ClienteId, string Nome, string CPF, long ContaFilhoteId, decimal ValorAporte);
}

// ===== Result models =====

public sealed record ExecutarCompraResult(
    DateTime DataExecucao,
    int TotalClientes,
    decimal TotalConsolidado,
    IReadOnlyList<OrdemCompraResult> OrdensCompra,
    IReadOnlyList<DistribuicaoClienteResult> Distribuicoes,
    IReadOnlyList<ResiduoResult> ResiduosCustMaster,
    int EventosIRPublicados,
    string Mensagem
);

public sealed record OrdemCompraResult(
    string Ticker,
    int QuantidadeTotal,
    decimal PrecoUnitario,
    decimal ValorTotal,
    IReadOnlyList<OrdemCompraDetalheResult> Detalhes
);

public sealed record OrdemCompraDetalheResult(string Tipo, string Ticker, int Quantidade);

public sealed record DistribuicaoClienteResult(
    long ClienteId,
    string Nome,
    decimal ValorAporte,
    List<DistribuicaoAtivoResult> Ativos
);

public sealed record DistribuicaoAtivoResult(string Ticker, int Quantidade);

public sealed record ResiduoResult(string Ticker, int Quantidade);

internal static class DistribuicaoClienteResultExtensions
{
    public static void AddOrMerge(this List<DistribuicaoAtivoResult> list, string ticker, int qtd)
    {
        var idx = list.FindIndex(x => x.Ticker.Equals(ticker, StringComparison.OrdinalIgnoreCase));
        if (idx >= 0)
            list[idx] = list[idx] with { Quantidade = list[idx].Quantidade + qtd };
        else
            list.Add(new DistribuicaoAtivoResult(ticker, qtd));
    }
}