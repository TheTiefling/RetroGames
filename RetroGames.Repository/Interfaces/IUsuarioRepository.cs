using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IUsuarioRepository
{
    Task<Usuario?> BuscarPorEmailAsync(string email);
    Task<int> InserirAsync(Usuario usuario);
    Task<bool> ExisteAdministradorAsync();
    Task GarantirPerfisAsync();
}
