using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.Configurations;

public static class InjecaoDependenciaConfig
{
    public static void RegistrarServicos(IServiceCollection services, string connectionString)
    {
        var repositoryConfig = new RepositoryConfig(connectionString);
        services.AddSingleton(repositoryConfig);

        services.AddScoped<IRepositorySet, RepositorySet>();
        services.AddScoped<IPlataformaRepository, PlataformaRepository>();
        services.AddScoped<IGeneroRepository, GeneroRepository>();
        services.AddScoped<ICondicaoJogoRepository, CondicaoJogoRepository>();
        services.AddScoped<IJogoRepository, JogoRepository>();
        services.AddScoped<IJogoGeneroRepository, JogoGeneroRepository>();

        services.AddScoped<IPlataformaService, PlataformaService>();
        services.AddScoped<IGeneroService, GeneroService>();
        services.AddScoped<ICondicaoJogoService, CondicaoJogoService>();
        services.AddScoped<IJogoService, JogoService>();
    }
}
