using Microsoft.AspNetCore.Mvc;
using TopFive.API.Contracts.Admin.Cesta;
using TopFive.API.Contracts.Admin.Cesta.Request;
using TopFive.API.Contracts.Admin.Cesta.Response;
using TopFive.Application.Services;

namespace TopFive.API.Controllers;

[ApiController]
[Route("api/admin/cesta")]
public sealed class AdminCestaController : ControllerBase
{
    private readonly CestasService _service;

    public AdminCestaController(CestasService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(typeof(CadastrarCestaResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Cadastrar([FromBody] CadastrarCestaRequest req, CancellationToken ct)
    {
        var itens = req.itens.Select(x => (x.ticker, x.percentual)).ToList();

        var result = await _service.CadastrarOuAlterarAsync(req.nome, itens, ct);

        // mensagem conforme contrato
        if (!result.RebalanceamentoDisparado)
        {
            var resp = new CadastrarCestaResponse(
                cestaId: result.Nova.Id,
                nome: result.Nova.Nome,
                ativa: result.Nova.Ativa,
                dataCriacao: result.Nova.DataCriacao,
                itens: result.Nova.ItensCesta.Select(i => new CestaItemResponse(i.Ticker, i.Percentual)).ToList(),
                rebalanceamentoDisparado: false,
                mensagem: "Primeira cesta cadastrada com sucesso."
            );

            return Created(string.Empty, resp);
        }

        // com rebalanceamento (contrato pede: cestaAnteriorDesativada + removidos/adicionados + mensagem)
        var anterior = result.CestaAnterior!;
        var resp2 = new CadastrarCestaResponse(
            cestaId: result.Nova.Id,
            nome: result.Nova.Nome,
            ativa: result.Nova.Ativa,
            dataCriacao: result.Nova.DataCriacao,
            itens: result.Nova.ItensCesta.Select(i => new CestaItemResponse(i.Ticker, i.Percentual)).ToList(),
            cestaAnteriorDesativada: new CestaAnteriorDesativadaResponse(anterior.Id, anterior.Nome, anterior.DataDesativacao!.Value),
            rebalanceamentoDisparado: true,
            ativosRemovidos: result.Removidos ?? new List<string>(),
            ativosAdicionados: result.Adicionados ?? new List<string>(),
            mensagem: $"Cesta atualizada. Rebalanceamento disparado para {result.TotalClientesAtivos} clientes ativos."
        );

        // por enquanto "0 clientes" até implementarmos o motor/consulta de clientes ativos.
        // quando tivermos ClientesRepository, a gente troca para o número real.
        return Created(string.Empty, resp2);
    }

    [HttpGet("atual")]
    [ProducesResponseType(typeof(ObterCestaAtualResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterAtual(CancellationToken ct)
    {
        var result = await _service.ObterAtualAsync(ct);

        var resp = new ObterCestaAtualResponse(
            cestaId: result.Cesta.Id,
            nome: result.Cesta.Nome,
            ativa: result.Cesta.Ativa,
            dataCriacao: result.Cesta.DataCriacao,
            itens: result.Itens.Select(i => new CestaItemAtualResponse(i.Ticker, i.Percentual, i.CotacaoAtual)).ToList()
        );

        return Ok(resp);
    }

    [HttpGet("historico")]
    [ProducesResponseType(typeof(ObterHistoricoCestasResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterHistorico(CancellationToken ct)
    {
        var cestas = await _service.ObterHistoricoAsync(ct);

        var resp = new ObterHistoricoCestasResponse(
            cestas: cestas.Select(c => new CestaHistoricoResponse(
                cestaId: c.Id,
                nome: c.Nome,
                ativa: c.Ativa,
                dataCriacao: c.DataCriacao,
                dataDesativacao: c.DataDesativacao,
                itens: c.ItensCesta.Select(i => new CestaItemResponse(i.Ticker, i.Percentual)).ToList()
            )).ToList()
        );

        return Ok(resp);
    }
}