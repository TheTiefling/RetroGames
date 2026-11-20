using Microsoft.AspNetCore.Authorization;
using RetroGames.Model.Constantes;

namespace RetroGames.WebApi.Configurations;

public static class AutorizacaoConfig
{
    public static IServiceCollection AddAutorizacaoRetroGames(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            options.AddPolicy(Politicas.Administrador, policy =>
                policy.RequireAuthenticatedUser()
                      .RequireRole(Perfis.Administrador));
        });

        return services;
    }
}