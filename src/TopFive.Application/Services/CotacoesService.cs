using System.Globalization;
using System.Text;
using TopFive.Application.Abstractions.Files;
using TopFive.Application.Abstractions.Persistence.Cotacao;
using TopFive.Application.Errors;
using TopFive.Application.Exceptions;

namespace TopFive.Application.Services;

public sealed class CotacoesService
{
    private readonly ICotacoesFileStore _fileStore;
    private readonly ICotacoesRepository _cotacoes;

    private static readonly HashSet<string> BdiPermitidos = new(StringComparer.Ordinal)
    {
        "02",
        "96"
    };

    private static readonly HashSet<int> MercadosPermitidos = new()
    {
        10, // 010
        20  // 020
    };

    private static readonly Encoding CotahistEncoding;

    static CotacoesService()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        CotahistEncoding = Encoding.GetEncoding("ISO-8859-1");
    }

    public CotacoesService(ICotacoesFileStore fileStore, ICotacoesRepository cotacoes)
    {
        _fileStore = fileStore;
        _cotacoes = cotacoes;
    }

    public async Task<ImportarCotacoesResult> ImportarAsync(DateOnly? dataReferencia, CancellationToken ct)
    {
        IReadOnlyList<string> files;

        if (dataReferencia is null)
        {
            files = await _fileStore.ListAsync("COTAHIST_D*.TXT", ct);
            if (files.Count == 0)
                throw new NotFoundException("Arquivo COTAHIST nao encontrado para a data.", ErrorCodes.COTACAO_NAO_ENCONTRADA);
        }
        else
        {
            var name = $"COTAHIST_D{dataReferencia:yyyyMMdd}.TXT";
            if (!await _fileStore.ExistsAsync(name, ct))
                throw new NotFoundException("Arquivo COTAHIST nao encontrado para a data.", ErrorCodes.COTACAO_NAO_ENCONTRADA);

            files = new[] { name };
        }

        var arquivosProcessados = 0;
        var linhasDetalheLidas = 0;
        var cotacoesInseridas = 0;
        var cotacoesIgnoradasDuplicadas = 0;

        foreach (var file in files)
        {
            if (!await _fileStore.ExistsAsync(file, ct))
                continue;

            await using var stream = await _fileStore.OpenReadAsync(file, ct);
            using var reader = new StreamReader(stream, CotahistEncoding, detectEncodingFromByteOrderMarks: true);

            string? line;
            while ((line = await reader.ReadLineAsync()) is not null)
            {
                if (line.Length < 245) continue;
                if (!line.StartsWith("01", StringComparison.Ordinal)) continue;

                linhasDetalheLidas++;

                var datpre = line.Substring(2, 8);
                if (!DateOnly.TryParseExact(datpre, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dataPregao))
                    continue;

                var codbdi = line.Substring(10, 2);
                if (!BdiPermitidos.Contains(codbdi))
                    continue;

                var ticker = line.Substring(12, 12).Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(ticker))
                    continue;

                var tpmercStr = line.Substring(24, 3).Trim();
                if (!int.TryParse(tpmercStr, out var tpmerc))
                    continue;

                if (!MercadosPermitidos.Contains(tpmerc))
                    continue;

                var precoAbertura = ParsePreco(line.Substring(56, 13));
                var precoMaximo = ParsePreco(line.Substring(69, 13));
                var precoMinimo = ParsePreco(line.Substring(82, 13));
                var precoFech = ParsePreco(line.Substring(108, 13)); // PREULT

                if (precoFech <= 0m) continue;

                if (await _cotacoes.ExistsAsync(ticker, dataPregao, ct))
                {
                    cotacoesIgnoradasDuplicadas++;
                    continue;
                }

                await _cotacoes.AddAsync(
                    ticker,
                    dataPregao,
                    precoAbertura,
                    precoFech,
                    precoMaximo,
                    precoMinimo,
                    ct);

                cotacoesInseridas++;
            }

            await _cotacoes.SaveAsync(ct);
            arquivosProcessados++;
        }

        if (arquivosProcessados == 0)
            throw new NotFoundException("Arquivo COTAHIST nao encontrado para a data.", ErrorCodes.COTACAO_NAO_ENCONTRADA);

        return new ImportarCotacoesResult(
            arquivosProcessados,
            linhasDetalheLidas,
            cotacoesInseridas,
            cotacoesIgnoradasDuplicadas
        );
    }

    private static decimal ParsePreco(string raw)
    {
        raw = raw.Trim();
        if (!long.TryParse(raw, out var n)) return 0m;
        return n / 100m;
    }
}

public sealed record ImportarCotacoesResult(
    int ArquivosProcessados,
    int LinhasDetalheLidas,
    int CotacoesInseridas,
    int CotacoesIgnoradasDuplicadas
);