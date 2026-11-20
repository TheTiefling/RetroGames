using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IUsuarioRepository
{
    Task<Usuario?> BuscarPorEmailAsync(string email);
    Task<Usuario?> BuscarPorIdAsync(int id);
    Task<int> InserirAsync(Usuario usuario);
    Task<bool> ExisteAdministradorAsync();
    Task GarantirPerfisAsync();
}