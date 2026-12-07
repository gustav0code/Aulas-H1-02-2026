using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/jogos")]
public class JogosController : ControllerBase
{
    private readonly IJogoService _jogoService;

    public JogosController(IJogoService jogoService)
    {
        _jogoService = jogoService;
    }

    // GET /api/jogos
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_jogoService.GetAllJogos());
    }

    // GET /api/jogos/5
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var jogo = _jogoService.GetByJogoId(id);
        if (jogo == null)
            return NotFound("Jogo não encontrado.");

        return Ok(jogo);
    }

    // POST /api/jogos
    [HttpPost]
    public IActionResult Add(Jogo jogo)
    {
        try
        {
            _jogoService.AddJogo(jogo);
            return StatusCode(201, "Jogo cadastrado com sucesso.");
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // PUT /api/jogos/5
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Jogo jogo)
    {
        if (_jogoService.GetByJogoId(id) == null)
            return NotFound("Jogo não encontrado.");

        jogo.Id = id;
        try
        {
            _jogoService.UpdateJogo(jogo);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // DELETE /api/jogos/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (_jogoService.GetByJogoId(id) == null)
            return NotFound("Jogo não encontrado.");

        _jogoService.DeleteJogo(id);
        return NoContent();
    }

    [HttpGet("genero/{genero}")]
    public IActionResult GetByGender(string genero)
    {
        return Ok(_jogoService.GetByGender(genero));
    }

    [HttpGet("ativos")]
    public IActionResult GetJogosAtivos()
    {
        return Ok(_jogoService.GetJogosAtivos());
    }

}