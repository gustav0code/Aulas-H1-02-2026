namespace CatalogoFilmes.Application.Exceptions;

/// <summary>O filme solicitado não existe (HTTP 404).</summary>
public class FilmeNaoEncontradoException(int id)
    : Exception($"Filme com id {id} não encontrado.");
