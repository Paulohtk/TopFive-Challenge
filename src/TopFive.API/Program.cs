using Microsoft.EntityFrameworkCore;
using TopFive.API.Middlewares;
using TopFive.Application.Abstractions.Files;
using TopFive.Application.Abstractions.Persistence.Cesta;
using TopFive.Application.Abstractions.Persistence.Cliente;
using TopFive.Application.Abstractions.Persistence.ContasGrafica;
using TopFive.Application.Abstractions.Persistence.Cotacao;
using TopFive.Application.Abstractions.Persistence.Custodia;
using TopFive.Application.Services;
using TopFive.Infrastructure.Files;
using TopFive.Infrastructure.Persistence;
using TopFive.Infrastructure.Persistence.Repositories.Cesta;
using TopFive.Infrastructure.Persistence.Repositories.Cliente;
using TopFive.Infrastructure.Persistence.Repositories.ContasGrafica;
using TopFive.Infrastructure.Persistence.Repositories.Cotacao;
using TopFive.Infrastructure.Persistence.Repositories.Custodia;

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