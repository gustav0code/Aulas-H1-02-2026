using CatalogoFilmes.Domain.Exceptions;

namespace CatalogoFilmes.Domain.Entities;

/// <summary>
/// Filme do catálogo. Protege suas invariantes: título e diretor obrigatórios
/// e ano de lançamento entre 1 e o ano atual.
/// </summary>
public class Filme
{
    public int Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Diretor { get; private set; } = string.Empty;
    public int AnoLancamento { get; private set; }
    public bool Disponivel { get; private set; }

    public Filme(string titulo, string diretor, int anoLancamento, bool disponivel)
    {
        Atualizar(titulo, diretor, anoLancamento, disponivel);
    }

    /// <summary>
    /// Altera os dados do filme. Tudo é validado antes de qualquer alteração,
    /// de modo que dados inválidos nunca deixam o filme em estado parcial.
    /// </summary>
    public void Atualizar(string titulo, string diretor, int anoLancamento, bool disponivel)
    {
        var tituloValidado = ValidarTextoObrigatorio(titulo, "título");
        var diretorValidado = ValidarTextoObrigatorio(diretor, "diretor");
        ValidarAnoLancamento(anoLancamento);

        Titulo = tituloValidado;
        Diretor = diretorValidado;
        AnoLancamento = anoLancamento;
        Disponivel = disponivel;
    }

    /// <summary>
    /// Atribui o identificador gerado pelo repositório. Só pode ser chamado uma vez,
    /// garantindo que o identificador não seja alterado depois.
    /// </summary>
    public void DefinirId(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException("O identificador do filme não pode ser alterado.");
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "O identificador deve ser positivo.");

        Id = id;
    }

    private static string ValidarTextoObrigatorio(string? valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DomainException($"O {campo} é obrigatório e não pode conter apenas espaços.");

        return valor.Trim();
    }

    private static void ValidarAnoLancamento(int ano)
    {
        var anoAtual = DateTime.Now.Year;
        if (ano <= 0 || ano > anoAtual)
            throw new DomainException(
                $"O ano de lançamento deve ser maior que zero e não superior a {anoAtual}.");
    }
}
