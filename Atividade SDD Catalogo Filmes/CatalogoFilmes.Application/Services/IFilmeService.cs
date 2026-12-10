using CatalogoFilmes.Application.DTOs;

namespace CatalogoFilmes.Application.Services;

/// <summary>Casos de uso do catálogo de filmes.</summary>
public interface IFilmeService
{
    IReadOnlyList<FilmeDto> Listar();
    FilmeDto ObterPorId(int id);
    FilmeDto Cadastrar(CriarFilmeDto dto);
    void Atualizar(int id, AtualizarFilmeDto dto);
    void Excluir(int id);
}
