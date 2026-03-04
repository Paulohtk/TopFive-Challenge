using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using TopFive.API.Middlewares;
using TopFive.Application.Abstractions.Files;
using TopFive.Application.Abstractions.Messaging;
using TopFive.Application.Abstractions.Motor;
using TopFive.Application.Abstractions.Persistence;
using TopFive.Application.Abstractions.Persistence.Cesta;
using TopFive.Application.Abstractions.Persistence.Cliente;
using TopFive.Application.Abstractions.Persistence.ContasGrafica;
using TopFive.Application.Abstractions.Persistence.Cotacao;
using TopFive.Application.Abstractions.Persistence.Custodia;
using TopFive.Application.Abstractions.Persistence.Distribuicao;
using TopFive.Application.Abstractions.Persistence.EventosIr;
using TopFive.Application.Abstractions.Persistence.OrdemCompra;
using TopFive.Application.Services;
using TopFive.Infrastructure.Files;
using TopFive.Infrastructure.Messaging;
using TopFive.Infrastructure.Persistence;
using TopFive.Infrastructure.Persistence.Repositories.Cesta;
using TopFive.Infrastructure.Persistence.Repositories.Cliente;
using TopFive.Infrastructure.Persistence.Repositories.ContasGrafica;
using TopFive.Infrastructure.Persistence.Repositories.Cotacao;
using TopFive.Infrastructure.Persistence.Repositories.Custodia;
using TopFive.Infrastructure.Persistence.Repositories.Distribuicao;
using TopFive.Infrastructure.Persistence.Repositories.EventosIr;
using TopFive.Infrastructure.Persistence.Repositories.OrdemCompra;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("MySql");

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseMySql(cs, ServerVersion.AutoDetect(cs));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IClientesRepository, ClientesRepository>();
builder.Services.AddScoped<IContasGraficasRepository, ContasGraficasRepository>();
builder.Services.AddScoped<ClientesService>();
builder.Services.AddScoped<CestasService>();
builder.Services.AddScoped<CotacoesService>();
builder.Services.AddScoped<ICestasRepository, CestasRepository>();
builder.Services.AddScoped<ICotacoesRepository, CotacoesRepository>();
builder.Services.AddScoped<ICotacoesFileStore, CotacoesFileStore>();
builder.Services.AddScoped<ContaMasterService>();
builder.Services.AddScoped<ICustodiasRepository, CustodiasRepository>();
builder.Services.AddScoped<IMotorCompraProgramadaService, MotorCompraProgramadaService>();
builder.Services.AddScoped<ITransactionManager, TransactionManager>();
builder.Services.AddScoped<IEventosIrRepository, EventosIrRepository>();
builder.Services.AddScoped<IOrdensCompraLookup, OrdensCompraRepository>();
builder.Services.AddScoped<IOrdensCompraRepository, OrdensCompraRepository>();
builder.Services.AddScoped<IDistribuicoesRepository, DistribuicoesRepository>();

builder.Services.AddSingleton(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    return new ProducerConfig
    {
        BootstrapServers = cfg["Kafka:BootstrapServers"]
    };
});

builder.Services.AddSingleton<IIrEventsPublisher>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var producerCfg = sp.GetRequiredService<ProducerConfig>();
    var topic = cfg["Kafka:TopicIrrfDedoDuro"] ?? "tax.irrf.dedoduro";
    return new KafkaIrEventsPublisher(producerCfg, topic);
});


var app = builder.Build();
app.UseMiddleware<RequestIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var repo = scope.ServiceProvider
        .GetRequiredService<IContasGraficasRepository>();

    await repo.EnsureMasterAsync();
}

app.Run();