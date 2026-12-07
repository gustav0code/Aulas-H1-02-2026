using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class JogoRepository : IJogoRepository
{
    private readonly DbContext _context;
    private const string Campos = "Id, Titulo, Genero, AnoLancamento, Desenvolvedora, CAST(Preco AS REAL) AS Preco, Ativo";

    public JogoRepository(DbContext context) => _context = context;

    public List<Jogo> GetAllJogos()
    {
        using var conn = _context.CreateConnection();
        return conn.Query<Jogo>($"SELECT {Campos} FROM Jogo").ToList();
    }

    public Jogo? GetByJogoId(int id)
    {
        using var conn = _context.CreateConnection();
        return conn.QueryFirstOrDefault<Jogo>($"SELECT {Campos} FROM Jogo WHERE Id = @Id", new { Id = id });
    }

    public Jogo? GetByTitulo(string titulo)
    {
        using var conn = _context.CreateConnection();
        return conn.QueryFirstOrDefault<Jogo>($"SELECT {Campos} FROM Jogo WHERE Titulo = @Titulo", new { Titulo = titulo });
    }

    public void AddJogo(Jogo jogo)
    {
        using var conn = _context.CreateConnection();
        conn.Execute(@"INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
                       VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo)", jogo);
    }

    public void UpdateJogo(Jogo jogo)
    {
        using var conn = _context.CreateConnection();
        conn.Execute(@"UPDATE Jogo SET Titulo = @Titulo, Genero = @Genero, AnoLancamento = @AnoLancamento,
                       Desenvolvedora = @Desenvolvedora, Preco = @Preco, Ativo = @Ativo
                       WHERE Id = @Id", jogo);
    }

    public void DeleteJogo(int id)
    {
        using var conn = _context.CreateConnection();
        conn.Execute("DELETE FROM Jogo WHERE Id = @Id", new { Id = id });
    }

    public List<Jogo> GetByGender(string genero)
    {
        using var conn = _context.CreateConnection();
        return conn.Query<Jogo>($"SELECT {Campos} FROM Jogo WHERE Genero = @Genero", new { Genero = genero }).ToList();
    }

    public List<Jogo> GetJogosAtivos()
    {
        using var conn = _context.CreateConnection();
        return conn.Query<Jogo>($"SELECT {Campos} FROM Jogo WHERE Ativo = 1").ToList();
    }
}