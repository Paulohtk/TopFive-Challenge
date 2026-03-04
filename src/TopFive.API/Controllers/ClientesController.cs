using Microsoft.AspNetCore.Mvc;
using TopFive.API.Contracts.Clientes;
using TopFive.API.Contracts.Clientes.Requests;
using TopFive.API.Contracts.Clientes.Responses;
using TopFive.Application.Services;

namespace TopFive.API.Controllers;

[ApiController]
[Route("api/clientes")]
public sealed class ClientesController : ControllerBase
{
    private readonly ClientesService _service;

    public ClientesController(ClientesService service) => _service = service;

    [HttpPost("adesao")]
    [ProducesResponseType(typeof(AdesaoClienteResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Aderir([FromBody] AdesaoClienteRequest req)
    {
        var (cliente, conta) = await _service.AderirAsync(req.nome, req.cpf, req.email, req.valorMensal);

        var resp = new AdesaoClienteResponse(
            clienteId: cliente.Id,
            nome: cliente.Nome,
            cpf: cliente.CPF,
            email: cliente.Email,
            valorMensal: cliente.ValorMensal,
            ativo: cliente.Ativo,
            dataAdesao: cliente.DataAdesao,
            contaGrafica: new ContaGraficaResponse(conta.Id, conta.NumeroConta, conta.Tipo.ToString(), conta.DataCriacao)
        );

        return Created(string.Empty, resp);
    }

    [HttpPost("{clienteId:long}/saida")]
    [ProducesResponseType(typeof(SaidaClienteResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Sair([FromRoute] long clienteId)
    {
        var cliente = await _service.SairAsync(clienteId);

        var resp = new SaidaClienteResponse(
            clienteId: cliente.Id,
            nome: cliente.Nome,
            ativo: false,
            dataSaida: DateTime.UtcNow,
            mensagem: "Adesao encerrada. Sua posicao em custodia foi mantida."
        );

        return Ok(resp);
    }

    [HttpPut("{clienteId:long}/valor-mensal")]
    [ProducesResponseType(typeof(AlterarValorMensalResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> AlterarValorMensal([FromRoute] long clienteId, [FromBody] AlterarValorMensalRequest req)
    {
        var (cliente, anterior) = await _service.AlterarValorMensalAsync(clienteId, req.novoValorMensal);

        var resp = new AlterarValorMensalResponse(
            clienteId: cliente.Id,
            valorMensalAnterior: anterior,
            valorMensalNovo: cliente.ValorMensal,
            dataAlteracao: DateTime.UtcNow,
            mensagem: "Valor mensal atualizado. O novo valor sera considerado a partir da proxima data de compra."
        );

        return Ok(resp);
    }
}