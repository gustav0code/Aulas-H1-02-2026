using CatalogoFilmes.Domain.Entities;

namespace CatalogoFilmes.Application.DTOs;

/// <summary>Representação de um filme nas respostas da API.</summary>
public record FilmeDto(int Id, string Titulo, string Diretor, int AnoLancamento, bool Disponivel)
{
    public static FilmeDto DeEntidade(Filme filme) =>
        new(filme.Id, filme.Titulo, filme.Diretor, filme.AnoLancamento, filme.Disponivel);
}
