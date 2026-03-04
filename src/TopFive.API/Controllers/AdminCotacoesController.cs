using Microsoft.AspNetCore.Mvc;
using TopFive.Application.Services;

namespace TopFive.API.Controllers;

[ApiController]
[Route("api/admin/cotacoes")]
public sealed class AdminCotacoesController : ControllerBase
{
    private readonly CotacoesService _service;

    public AdminCotacoesController(CotacoesService service) => _service = service;

    /// <summary>
    /// Importa cotações do(s) arquivo(s) COTAHIST na pasta "cotacoes/".
    /// - Sem query: importa todos os arquivos COTAHIST_D*.TXT
    /// - Com dataReferencia: importa apenas COTAHIST_DyyyyMMdd.TXT
    /// </summary>
    [HttpPost("importar")]
    [ProducesResponseType(typeof(ImportarCotacoesResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ImportarCotacoesResponse>> Importar(
        [FromQuery] DateOnly? dataReferencia,
        CancellationToken ct)
    {
        var r = await _service.ImportarAsync(dataReferencia, ct);

        return Ok(new ImportarCotacoesResponse(
            dataReferencia,
            r.ArquivosProcessados,
            r.LinhasDetalheLidas,
            r.CotacoesInseridas,
            r.CotacoesIgnoradasDuplicadas,
            "Importacao de cotacoes finalizada com sucesso."
        ));
    }
}

public sealed record ImportarCotacoesResponse(
    DateOnly? DataReferencia,
    int ArquivosProcessados,
    int LinhasDetalheLidas,
    int CotacoesInseridas,
    int CotacoesIgnoradasDuplicadas,
    string Mensagem
);