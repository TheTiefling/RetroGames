using RetroGames.Services;

namespace RetroGames.WebApi.Configurations;

public sealed class InicializarAdministradorHostedService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<InicializarAdministradorHostedService> _logger;

    public InicializarAdministradorHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<InicializarAdministradorHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var email = Environment.GetEnvironmentVariable("AdminInicial__Email");
        var senha = Environment.GetEnvironmentVariable("AdminInicial__Senha");

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(senha))
        {
            throw new InvalidOperationException(
                "Configure AdminInicial__Email e AdminInicial__Senha no arquivo .env.");
        }

        var nome = Environment.GetEnvironmentVariable("AdminInicial__Nome")
            ?? "Administrador";

        using var scope = _scopeFactory.CreateScope();

        var autenticacao = scope.ServiceProvider
            .GetRequiredService<IAutenticacaoService>();

        await autenticacao.GarantirAdministradorInicialAsync(
            email,
            senha,
            nome);

        _logger.LogInformation(
            "Verificação do administrador inicial concluída.");
    }

    public Task StopAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;
}