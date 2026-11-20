using DotNetEnv;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.Cookies;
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

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "RetroGames.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;

        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsJsonAsync(new RetroGamesResponseApiModel(
                    ResponseCodes.NAO_AUTENTICADO.Code,
                    ResponseCodes.NAO_AUTENTICADO.DefaultMessage));
            },
            OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsJsonAsync(new RetroGamesResponseApiModel(
                    ResponseCodes.ACESSO_NEGADO.Code,
                    ResponseCodes.ACESSO_NEGADO.DefaultMessage));
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrador", policy =>
        policy.RequireAuthenticatedUser().RequireRole("Administrador"));
});

builder.Services.AddHostedService<InicializarAdministradorHostedService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "RetroGames API v1");
    });
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();