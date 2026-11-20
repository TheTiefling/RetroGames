namespace RetroGames.Services;

public interface IUsuarioAtualService
{
    bool EstaAutenticado { get; }
    int? UsuarioId { get; }
    bool EhAdministrador { get; }
}