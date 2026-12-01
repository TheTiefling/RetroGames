using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public sealed class AutenticacaoService : IAutenticacaoService
{
    private readonly IUsuarioRepository _repository;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public AutenticacaoService(
        IUsuarioRepository repository,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Usuario?> AutenticarAsync(string email, string senha)
    {
        var usuario = await _repository.BuscarPorEmailAsync(email.Trim());

        if (usuario is null || !usuario.Ativo)
            return null;

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.SenhaHash,
            senha);

        return resultado is PasswordVerificationResult.Success
            or PasswordVerificationResult.SuccessRehashNeeded
            ? usuario
            : null;
    }

    public async Task<Usuario> CadastrarAsync(
        string nome,
        string email,
        string senha)
    {
        nome = nome.Trim();
        email = email.Trim().ToLowerInvariant();

        if (await _repository.BuscarPorEmailAsync(email) is not null)
            throw new BusinessRuleException(
                BusinessErrors.EMAIL_JA_CADASTRADO);

        var usuario = new Usuario
        {
            Nome = nome,
            Email = email,
            Ativo = true,
            DataCadastro = DateTime.UtcNow,
            IdPerfil = Perfis.IdCliente
        };

        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, senha);

        try
        {
            usuario.Id = await _repository.InserirAsync(usuario);
            return usuario;
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(
                BusinessErrors.EMAIL_JA_CADASTRADO);
        }
    }

    public async Task GarantirAdministradorInicialAsync(
        string email,
        string senha,
        string nome = "Administrador")
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("O e-mail do administrador Ã© obrigatÃ³rio.");

        if (string.IsNullOrWhiteSpace(senha))
            throw new ArgumentException("A senha do administrador Ã© obrigatÃ³ria.");

        await _repository.GarantirPerfisAsync();

        if (await _repository.ExisteAdministradorAsync())
            return;

        email = email.Trim().ToLowerInvariant();

        if (await _repository.BuscarPorEmailAsync(email) is not null)
        {
            throw new InvalidOperationException(
                "O e-mail configurado para o administrador jÃ¡ pertence a outro usuÃ¡rio.");
        }

        var administrador = new Usuario
        {
            Nome = string.IsNullOrWhiteSpace(nome)
                ? "Administrador"
                : nome.Trim(),
            Email = email,
            Ativo = true,
            DataCadastro = DateTime.UtcNow,
            IdPerfil = Perfis.IdAdministrador
        };

        administrador.SenhaHash = _passwordHasher.HashPassword(
            administrador,
            senha);

        await _repository.InserirAsync(administrador);
    }
}