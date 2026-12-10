namespace CatalogoFilmes.Application.Exceptions;

/// <summary>Já existe filme com o mesmo título e diretor (HTTP 409).</summary>
public class FilmeDuplicadoException(string titulo, string diretor)
    : Exception($"Já existe um filme com o título '{titulo}' e diretor '{diretor}'.");
