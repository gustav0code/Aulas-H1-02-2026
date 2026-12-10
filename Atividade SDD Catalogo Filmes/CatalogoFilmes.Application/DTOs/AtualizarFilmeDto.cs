namespace CatalogoFilmes.Application.DTOs;

/// <summary>
/// Dados para atualizar um filme. Não possui Id: o identificador vem apenas da rota
/// e nunca é alterado.
/// </summary>
public class AtualizarFilmeDto
{
    /// <example>Cidade de Deus</example>
    public string Titulo { get; init; } = string.Empty;

    /// <example>Fernando Meirelles</example>
    public string Diretor { get; init; } = string.Empty;

    /// <example>2002</example>
    public int AnoLancamento { get; init; }

    /// <example>false</example>
    public bool Disponivel { get; init; } = true;
}
