using CatalogoFilmes.API.Handlers;
using CatalogoFilmes.Application.Services;
using CatalogoFilmes.Domain.Repositories;
using CatalogoFilmes.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Erros no formato ProblemDetails + tradução das exceções de negócio (400/404/409).
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExcecaoHandler>();

// Injeção de dependência.
// Singleton: a mesma lista em memória é usada em todas as requisições.
builder.Services.AddSingleton<IFilmeRepository, FilmeRepository>();
builder.Services.AddScoped<IFilmeService, FilmeService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // Documento OpenAPI em /openapi/v1.json
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
