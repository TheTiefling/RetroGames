using Microsoft.AspNetCore.Diagnostics;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is BusinessRuleException businessEx)
        {
            httpContext.Response.StatusCode = (int)businessEx.Erro.Status;

            var resposta = new RetroGamesResponseApiModel(
                businessEx.Erro.Code,
                businessEx.Message
            );

            await httpContext.Response.WriteAsJsonAsync(resposta, cancellationToken);
            return true;
        }

        _logger.LogError(exception, "Erro interno não tratado: {Message}", exception.Message);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var respostaGenerica = new RetroGamesResponseApiModel(
            ResponseCodes.ERRO.Code,
            ResponseCodes.ERRO.DefaultMessage
        );

        await httpContext.Response.WriteAsJsonAsync(respostaGenerica, cancellationToken);
        return true;
    }
}