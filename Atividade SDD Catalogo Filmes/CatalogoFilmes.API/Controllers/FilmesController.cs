using CatalogoFilmes.Application.DTOs;
using CatalogoFilmes.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoFilmes.API.Controllers;

/// <summary>Gerenciamento dos filmes do catálogo.</summary>
[ApiController]
[Route("api/filmes")]
[Produces("application/json")]
public class FilmesController(IFilmeService filmeService) : ControllerBase
{
    /// <summary>Lista todos os filmes (lista vazia se não houver registros).</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<FilmeDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<FilmeDto>> Listar() =>
        Ok(filmeService.Listar());

    /// <summary>Consulta um filme pelo identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<FilmeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<FilmeDto> ObterPorId(int id) =>
        Ok(filmeService.ObterPorId(id));

    /// <summary>Cadastra um novo filme.</summary>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType<FilmeDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public ActionResult<FilmeDto> Cadastrar(CriarFilmeDto dto)
    {
        var filme = filmeService.Cadastrar(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = filme.Id }, filme);
    }

    /// <summary>Atualiza todos os dados de um filme existente.</summary>
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public IActionResult Atualizar(int id, AtualizarFilmeDto dto)
    {
        filmeService.Atualizar(id, dto);
        return NoContent();
    }

    /// <summary>Exclui um filme.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public IActionResult Excluir(int id)
    {
        filmeService.Excluir(id);
        return NoContent();
    }
}
