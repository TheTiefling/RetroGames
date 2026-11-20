using RetroGames.Model.Model;

namespace RetroGames.Services;

public interface IAutenticacaoService
{
    Task<Usuario?> AutenticarAsync(string email, string senha);

    Task<Usuario> CadastrarAsync(
        string nome,
        string email,
        string senha);

    Task GarantirAdministradorInicialAsync(
        string email,
        string senha,
        string nome = "Administrador");
}