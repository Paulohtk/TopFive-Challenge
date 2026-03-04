using Microsoft.AspNetCore.Mvc;
using TopFive.API.Contracts.Motor;
using TopFive.API.Contracts.Motor.Request;
using TopFive.API.Contracts.Motor.Response;
using TopFive.Application.Abstractions.Motor;

namespace TopFive.API.Controllers;

[ApiController]
[Route("api/motor")]
public sealed class MotorController : ControllerBase
{
    private readonly IMotorCompraProgramadaService _motor;

    public MotorController(IMotorCompraProgramadaService motor) => _motor = motor;

    /// <summary>
    /// Executa a compra programada na data informada (ou hoje, se omitido).
    /// </summary>
    /// <param name="data">Data no formato yyyy-MM-dd. Se omitida, usa hoje (local).</param>
    [HttpPost("executar-compra")]
    [ProducesResponseType(typeof(ExecutarCompraResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ExecutarCompraResponse>> ExecutarCompra(
        [FromQuery] DateOnly? data,
        CancellationToken ct)
    {
        // API só escolhe a data e delega pro Application
        var dataRef = data ?? DateOnly.FromDateTime(DateTime.Now);

        var result = await _motor.ExecutarCompraAsync(dataRef, modoWorker: false, ct);

        var response = new ExecutarCompraResponse(
            DataExecucao: result.DataExecucao,
            TotalClientes: result.TotalClientes,
            TotalConsolidado: result.TotalConsolidado,
            OrdensCompra: result.OrdensCompra.Select(o => new OrdemCompraResponse(
                Ticker: o.Ticker,
                QuantidadeTotal: o.QuantidadeTotal,
                PrecoUnitario: o.PrecoUnitario,
                ValorTotal: o.ValorTotal,
                Detalhes: o.Detalhes.Select(d => new OrdemCompraDetalheResponse(
                    Tipo: d.Tipo,
                    Ticker: d.Ticker,
                    Quantidade: d.Quantidade
                )).ToList()
            )).ToList(),
            Distribuicoes: result.Distribuicoes.Select(c => new DistribuicaoResponse(
                ClienteId: c.ClienteId,
                Nome: c.Nome,
                ValorAporte: c.ValorAporte,
                Ativos: c.Ativos.Select(a => new DistribuicaoAtivoResponse(a.Ticker, a.Quantidade)).ToList()
            )).ToList(),
            ResiduosCustMaster: result.ResiduosCustMaster.Select(r => new ResiduoResponse(r.Ticker, r.Quantidade)).ToList(),
            EventosIRPublicados: result.EventosIRPublicados,
            Mensagem: result.Mensagem
        );

        return Ok(response);
    }
}