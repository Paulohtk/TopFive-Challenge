using Microsoft.AspNetCore.Mvc;
using TopFive.API.Contracts.ContaMaster;
using TopFive.Application.Services;

namespace TopFive.API.Controllers;

[ApiController]
[Route("api/admin/conta-master")]
public sealed class AdminContaMasterController : ControllerBase
{
    private readonly ContaMasterService _service;

    public AdminContaMasterController(ContaMasterService service) => _service = service;

    [HttpGet("custodia")]
    [ProducesResponseType(typeof(ContaMasterCustodiaResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ContaMasterCustodiaResponse>> GetCustodia(CancellationToken ct)
    {
        var r = await _service.ConsultarCustodiaAsync(ct);

        var response = new ContaMasterCustodiaResponse
        {
            ContaMaster = new ContaMasterInfoDto
            {
                Id = r.ContaMaster.Id,
                NumeroConta = r.ContaMaster.NumeroConta,
                Tipo = r.ContaMaster.Tipo
            },
            Custodia = r.Custodia.Select(x => new CustodiaMasterItemDto
            {
                Ticker = x.Ticker,
                Quantidade = x.Quantidade,
                PrecoMedio = x.PrecoMedio,
                ValorAtual = x.ValorAtual,
                Origem = x.Origem
            }).ToList(),
            ValorTotalResiduo = r.ValorTotalResiduo
        };

        return Ok(response);
    }
}