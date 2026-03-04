using TopFive.Application.Services;

namespace TopFive.Application.Abstractions.Motor;

public interface IMotorCompraProgramadaService
{
    Task<ExecutarCompraResult> ExecutarCompraAsync(DateOnly dataReferencia, bool modoWorker, CancellationToken ct = default);
}