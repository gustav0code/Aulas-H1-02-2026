using CatalogoFilmes.Domain.Entities;

namespace CatalogoFilmes.Domain.Repositories;

/// <summary>
/// Contrato de persistência de filmes. A implementação fica na camada de infraestrutura.
/// </summary>
public interface IFilmeRepository
{
    IReadOnlyList<Filme> ObterTodos();
    Filme? ObterPorId(int id);

    /// <summary>
    /// Indica se existe filme com o mesmo título e diretor (sem diferenciar maiúsculas
    /// e minúsculas), desconsiderando o filme de id <paramref name="idIgnorado"/>.
    /// </summary>
    bool ExisteComTituloEDiretor(string titulo, string diretor, int? idIgnorado = null);

    /// <summary>Grava o filme e gera seu identificador.</summary>
    void Adicionar(Filme filme);
    void Atualizar(Filme filme);
    bool Remover(int id);
}
