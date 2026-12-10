namespace CatalogoFilmes.Domain.Exceptions;

/// <summary>
/// Violação de uma regra de negócio da entidade (dados inválidos).
/// </summary>
public class DomainException(string mensagem) : Exception(mensagem);
