using Microsoft.AspNetCore.Authentication.Cookies;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Configurations;

public static class AutenticacaoConfig
{
    public static IServiceCollection AddAutenticacaoRetroGames(
        this IServiceCollection services,
        IWebHostEnvironment ambiente)
    {
        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "retrogames.sessao";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = ambiente.IsDevelopment()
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
                        return context.Response.WriteAsJsonAsync(
                            new RetroGamesResponseApiModel(
                                ResponseCodes.NAO_AUTENTICADO.Code,
                                ResponseCodes.NAO_AUTENTICADO.DefaultMessage));
                    },
                    OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsJsonAsync(
                            new RetroGamesResponseApiModel(
                                ResponseCodes.ACESSO_NEGADO.Code,
                                ResponseCodes.ACESSO_NEGADO.DefaultMessage));
                    }
                };
            });

        return services;
    }
}