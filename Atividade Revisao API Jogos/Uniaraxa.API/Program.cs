using Uniaraxa.Infra.Context;
using Microsoft.Data.Sqlite;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Repositories;
using Uniaraxa.Service.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var config = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string ausente."));
config.DataSource = Path.GetFullPath(config.DataSource, builder.Environment.ContentRootPath);
config.Mode = SqliteOpenMode.ReadWriteCreate;
config.ForeignKeys = true;
var context = new DbContext(config.ToString());
using (var connection = context.CreateConnection())
{
    connection.Open(); // Valida o arquivo antes de iniciar a API.
}
builder.Services.AddSingleton(context);
builder.Services.AddSingleton<DatabaseInitializer>();

builder.Services.AddScoped<IJogoRepository, JogoRepository>();
builder.Services.AddScoped<IJogoService, JogoService>();

var app = builder.Build();
app.Services.GetRequiredService<DatabaseInitializer>().Initialize();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.MapGet("/health", (DbContext db) =>
{
    using var connection = db.CreateConnection();
    connection.Open();
    return Results.Ok(new { status = "ok", banco = "SQLite" });
});
app.Run();
