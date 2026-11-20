using DotNetEnv;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configurations;
using RetroGames.WebApi.Filters;
using RetroGames.WebApi.Middlewares;
using RetroGames.WebApi.Validators;
using System.Text.Json;

Env.TraversePath().Load();

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Default");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string não encontrada. Verifique a variável ConnectionStrings__Default no arquivo .env.");
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRepositorios(connectionString);
builder.Services.AddServicosDeNegocio();
builder.Services.AddValidatorsFromAssemblyContaining<InserirPlataformaRequestValidator>();

builder.Services
    .AddControllers(opcoes => opcoes.Filters.Add<FluentValidationFilter>())
    .ConfigureApiBehaviorOptions(opcoes =>
    {
        opcoes.InvalidModelStateResponseFactory = contexto =>
        {
            var erros = contexto.ModelState
                .Where(item => item.Value is not null && item.Value.Errors.Count > 0)
                .SelectMany(item => item.Value!.Errors.Select(erro => new
                {
                    Campo = string.IsNullOrWhiteSpace(item.Key)
                        ? "request"
                        : JsonNamingPolicy.CamelCase.ConvertName(item.Key.TrimStart('$', '.')),
                    Mensagem = string.IsNullOrWhiteSpace(erro.ErrorMessage)
                        ? "Valor informado inválido."
                        : erro.ErrorMessage
                }))
                .GroupBy(item => item.Campo)
                .ToDictionary(
                    grupo => grupo.Key,
                    grupo => grupo.Select(item => item.Mensagem).ToArray()
                );

            var resposta = new RetroGamesResponseApiModel<Dictionary<string, string[]>>
            {
                ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO.Code,
                ErrorMessage = ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage,
                Data = erros
            };

            return new BadRequestObjectResult(resposta);
        };
    });

builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddAutenticacaoRetroGames(builder.Environment);
builder.Services.AddAutorizacaoRetroGames();
builder.Services.AddHostedService<InicializarAdministradorHostedService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "RetroGames API v1");
    });
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();