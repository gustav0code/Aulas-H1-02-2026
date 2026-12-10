namespace CatalogoFilmes.Application.DTOs;

/// <summary>Dados para cadastrar um filme. O identificador é gerado pelo sistema.</summary>
public class CriarFilmeDto
{
    /// <example>Cidade de Deus</example>
    public string Titulo { get; init; } = string.Empty;

    /// <example>Fernando Meirelles</example>
    public string Diretor { get; init; } = string.Empty;

    /// <example>2002</example>
    public int AnoLancamento { get; init; }

    /// <example>true</example>
    public bool Disponivel { get; init; } = true;
}
