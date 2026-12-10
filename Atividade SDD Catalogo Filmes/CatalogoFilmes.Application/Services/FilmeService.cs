using CatalogoFilmes.Application.DTOs;
using CatalogoFilmes.Application.Exceptions;
using CatalogoFilmes.Domain.Entities;
using CatalogoFilmes.Domain.Repositories;

namespace CatalogoFilmes.Application.Services;

public class FilmeService(IFilmeRepository repositorio) : IFilmeService
{
    // Serializa as escritas: a verificação de duplicidade e a gravação precisam ser
    // atômicas, senão duas requisições simultâneas poderiam gravar o mesmo filme.
    // É estático porque o serviço é Scoped (uma instância por requisição).
    private static readonly Lock EscritaLock = new();

    public IReadOnlyList<FilmeDto> Listar() =>
        repositorio.ObterTodos().Select(FilmeDto.DeEntidade).ToList();

    public FilmeDto ObterPorId(int id) =>
        FilmeDto.DeEntidade(ObterExistente(id));

    public FilmeDto Cadastrar(CriarFilmeDto dto)
    {
        // A entidade valida os dados (400) antes de qualquer acesso ao repositório.
        var filme = new Filme(dto.Titulo, dto.Diretor, dto.AnoLancamento, dto.Disponivel);

        lock (EscritaLock)
        {
            GarantirQueNaoEhDuplicado(filme.Titulo, filme.Diretor, idIgnorado: null);
            repositorio.Adicionar(filme);
        }

        return FilmeDto.DeEntidade(filme);
    }

    public void Atualizar(int id, AtualizarFilmeDto dto)
    {
        lock (EscritaLock)
        {
            var filme = ObterExistente(id);

            // Valida em um objeto temporário para não tocar no filme gravado se os dados
            // forem inválidos e para comparar a duplicidade com os valores já aparados.
            var dadosNovos = new Filme(dto.Titulo, dto.Diretor, dto.AnoLancamento, dto.Disponivel);
            GarantirQueNaoEhDuplicado(dadosNovos.Titulo, dadosNovos.Diretor, idIgnorado: id);

            filme.Atualizar(dadosNovos.Titulo, dadosNovos.Diretor, dadosNovos.AnoLancamento, dadosNovos.Disponivel);
            repositorio.Atualizar(filme);
        }
    }

    public void Excluir(int id)
    {
        lock (EscritaLock)
        {
            if (!repositorio.Remover(id))
                throw new FilmeNaoEncontradoException(id);
        }
    }

    private Filme ObterExistente(int id) =>
        repositorio.ObterPorId(id) ?? throw new FilmeNaoEncontradoException(id);

    private void GarantirQueNaoEhDuplicado(string titulo, string diretor, int? idIgnorado)
    {
        if (repositorio.ExisteComTituloEDiretor(titulo, diretor, idIgnorado))
            throw new FilmeDuplicadoException(titulo, diretor);
    }
}
