using Despensa360.Domain.Common;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Despensa360.Api.Infrastructure;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(exception);
        logger.LogError(exception, "Ocurrió un error en la solicitud: {Message}", exception.Message);

        var problemDetails = exception switch
        {
            DomainException domainEx => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Regla de negocio violada",
                Detail = domainEx.Message
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ha ocurrido un error inesperado."
            }
        };

        httpContext?.Response.StatusCode = problemDetails!.Status!.Value;

        await (httpContext?.Response.WriteAsJsonAsync(problemDetails, cancellationToken)!).ConfigureAwait(false);

        return true;
    }
}