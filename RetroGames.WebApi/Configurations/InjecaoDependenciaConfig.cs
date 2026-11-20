using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.Configurations;

public static class InjecaoDependenciaConfig
{
    public static void RegistrarServicos(IServiceCollection services, string connectionString)
    {
        services.AddScoped<RepositoryConfig>(_ => new RepositoryConfig(connectionString));

        services.AddScoped<IPlataformaRepository, PlataformaRepository>();
        services.AddScoped<IJogoRepository, JogoRepository>();
        services.AddScoped<IJogoGeneroRepository, JogoGeneroRepository>();
        services.AddScoped<IGeneroRepository, GeneroRepository>();
        services.AddScoped<ICondicaoJogoRepository, CondicaoJogoRepository>();

        services.AddScoped<IUsuarioRepository>(_ => new UsuarioRepository(connectionString));

        services.AddScoped<IRepositorySet, RepositorySet>();

        services.AddScoped<IPlataformaService, PlataformaService>();
        services.AddScoped<IJogoService, JogoService>();
        services.AddScoped<IGeneroService, GeneroService>();
        services.AddScoped<ICondicaoJogoService, CondicaoJogoService>();
        services.AddScoped<IAutenticacaoService, AutenticacaoService>();

        services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
    }
}