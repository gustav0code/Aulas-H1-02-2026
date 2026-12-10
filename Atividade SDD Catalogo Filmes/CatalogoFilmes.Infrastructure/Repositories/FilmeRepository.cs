using CatalogoFilmes.Domain.Entities;
using CatalogoFilmes.Domain.Repositories;

namespace CatalogoFilmes.Infrastructure.Repositories;

/// <summary>
/// Repositório em memória. Deve ser registrado como Singleton para manter os dados
/// entre requisições; o acesso à lista é protegido por lock.
/// </summary>
public class FilmeRepository : IFilmeRepository
{
    private readonly List<Filme> _filmes = [];
    private readonly Lock _lock = new();
    private int _proximoId = 1;

    public IReadOnlyList<Filme> ObterTodos()
    {
        lock (_lock)
        {
            return _filmes.OrderBy(f => f.Id).ToList();
        }
    }

    public Filme? ObterPorId(int id)
    {
        lock (_lock)
        {
            return _filmes.FirstOrDefault(f => f.Id == id);
        }
    }

    public bool ExisteComTituloEDiretor(string titulo, string diretor, int? idIgnorado = null)
    {
        var tituloNormalizado = titulo.Trim();
        var diretorNormalizado = diretor.Trim();

        lock (_lock)
        {
            return _filmes.Any(f =>
                f.Id != idIgnorado &&
                string.Equals(f.Titulo, tituloNormalizado, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(f.Diretor, diretorNormalizado, StringComparison.OrdinalIgnoreCase));
        }
    }

    public void Adicionar(Filme filme)
    {
        lock (_lock)
        {
            filme.DefinirId(_proximoId++);
            _filmes.Add(filme);
        }
    }

    public void Atualizar(Filme filme)
    {
        lock (_lock)
        {
            var indice = _filmes.FindIndex(f => f.Id == filme.Id);
            if (indice >= 0)
                _filmes[indice] = filme;
        }
    }

    public bool Remover(int id)
    {
        lock (_lock)
        {
            return _filmes.RemoveAll(f => f.Id == id) > 0;
        }
    }
}
