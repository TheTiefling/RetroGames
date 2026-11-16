using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using System.Text.Json;

namespace RetroGames.WebApi.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is BusinessRuleException businessEx)
        {
            httpContext.Response.StatusCode = (int)businessEx.Erro.Status;
            httpContext.Response.ContentType = "application/json";

            var response = new RetroGamesResponseApiModel<object>
            {
                Code = businessEx.Erro.Code.ToString(),
                Message = businessEx.Message,
                Data = null
            };

            await httpContext.Response.WriteAsync(JsonSerializer.Serialize(response), cancellationToken);
            return true;
        }

        _logger.LogError(exception, "Erro interno não tratado: {Message}", exception.Message);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        httpContext.Response.ContentType = "application/json";

        var genericResponse = new RetroGamesResponseApiModel<object>
        {
            Code = ResponseCodes.ERRO,
            Message = "Ocorreu um erro interno no servidor.",
            Data = null
        };

        await httpContext.Response.WriteAsync(JsonSerializer.Serialize(genericResponse), cancellationToken);
        return true;
    }
}
