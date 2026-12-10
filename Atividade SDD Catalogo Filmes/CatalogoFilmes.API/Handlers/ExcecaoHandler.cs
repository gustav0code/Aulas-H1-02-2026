using CatalogoFilmes.Application.Exceptions;
using CatalogoFilmes.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoFilmes.API.Handlers;

/// <summary>
/// Ponto único de tradução das exceções de negócio para respostas HTTP (ProblemDetails).
/// </summary>
public class ExcecaoHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        (int status, string titulo)? resposta = exception switch
        {
            DomainException => (StatusCodes.Status400BadRequest, "Dados inválidos"),
            FilmeNaoEncontradoException => (StatusCodes.Status404NotFound, "Filme não encontrado"),
            FilmeDuplicadoException => (StatusCodes.Status409Conflict, "Filme duplicado"),
            _ => null
        };

        if (resposta is null)
            return false; // erro inesperado: segue o tratamento padrão (500)

        httpContext.Response.StatusCode = resposta.Value.status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = resposta.Value.status,
                Title = resposta.Value.titulo,
                Detail = exception.Message
            }
        });
    }
}
