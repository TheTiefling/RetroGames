using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RetroGames.WebApi.ApiModels;
using System.Text.Json;

namespace RetroGames.WebApi.Filters;

public class FluentValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        foreach (var argumento in context.ActionArguments.Values)
        {
            if (argumento is null)
                continue;

            var tipoValidador = typeof(IValidator<>).MakeGenericType(argumento.GetType());
            var validador = context.HttpContext.RequestServices.GetService(tipoValidador) as IValidator;

            if (validador is null)
                continue;

            var tipoContexto = typeof(ValidationContext<>).MakeGenericType(argumento.GetType());
            var contextoValidacao = (IValidationContext)Activator.CreateInstance(tipoContexto, argumento)!;

            var resultado = await validador.ValidateAsync(
                contextoValidacao,
                context.HttpContext.RequestAborted
            );

            if (resultado.IsValid)
                continue;

            var erros = resultado.Errors
                .GroupBy(erro => JsonNamingPolicy.CamelCase.ConvertName(erro.PropertyName))
                .ToDictionary(
                    grupo => grupo.Key,
                    grupo => grupo.Select(erro => erro.ErrorMessage).ToArray()
                );

            var resposta = new RetroGamesResponseApiModel<Dictionary<string, string[]>>
            {
                ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO.Code,
                ErrorMessage = ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage,
                Data = erros
            };

            context.Result = new BadRequestObjectResult(resposta);
            return;
        }

        await next();
    }
}