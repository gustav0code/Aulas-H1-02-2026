using Dapper;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(DbContext context)
{
    public void Initialize()
    {
        using var connection = context.CreateConnection();
        connection.Open();

        // EXEMPLO: adapte o SQL às tabelas do enunciado.
        /*
        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Produto (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nome TEXT NOT NULL,
                Preco REAL NOT NULL,
                Estoque INTEGER NOT NULL
            );
        ");
        */

        connection.Execute(@"
    CREATE TABLE IF NOT EXISTS Jogo (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        Titulo VARCHAR(150) NOT NULL UNIQUE,
        Genero VARCHAR(150) NOT NULL,
        AnoLancamento Int NOT NULL,
        Desenvolvedora VARCHAR(150) NOT NULL,
        Preco Decimal NOT NULL,
        Ativo Int NOT NULL
    );
");
    }
}
