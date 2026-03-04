
using TopFive.Application.Abstractions.Motor;

namespace TopFive.Worker;

public sealed class CompraProgramadaWorker : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<CompraProgramadaWorker> _logger;

    public CompraProgramadaWorker(IServiceProvider sp, ILogger<CompraProgramadaWorker> logger)
    {
        _sp = sp;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // roda todo dia às 08:00 (local) — simples e suficiente pro desafio
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = DateTime.Now;
                var next = new DateTime(now.Year, now.Month, now.Day, 8, 0, 0);

                if (now >= next) next = next.AddDays(1);

                var delay = next - now;
                await Task.Delay(delay, stoppingToken);

                var hoje = DateOnly.FromDateTime(DateTime.Now);
                if (!IsDiaCompra(hoje))
                {
                    _logger.LogInformation("Hoje {Hoje} nao e dia de compra. Skip.", hoje);
                    continue;
                }

                using var scope = _sp.CreateScope();
                var motor = scope.ServiceProvider.GetRequiredService<IMotorCompraProgramadaService>();

                var result = await motor.ExecutarCompraAsync(hoje, modoWorker: true, stoppingToken);
                _logger.LogInformation("Worker compra: {Msg}", result.Mensagem);
            }
            catch (OperationCanceledException)
            {
                // shutdown
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no worker de compra programada.");
            }
        }
    }

    // RN-020..RN-022 com simplificação: dias úteis = seg-sex
    private static bool IsDiaCompra(DateOnly hoje)
    {
        var datas = new[]
        {
            AjustarParaDiaUtil(new DateOnly(hoje.Year, hoje.Month, 5)),
            AjustarParaDiaUtil(new DateOnly(hoje.Year, hoje.Month, 15)),
            AjustarParaDiaUtil(new DateOnly(hoje.Year, hoje.Month, 25))
        };

        return datas.Contains(hoje);
    }

    private static DateOnly AjustarParaDiaUtil(DateOnly d)
    {
        // sábado/domingo -> próxima segunda
        while (d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            d = d.AddDays(1);

        return d;
    }
}