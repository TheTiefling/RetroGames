using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using RetroGames.Model.Constantes;
using RetroGames.Services;

namespace RetroGames.WebApi.Services;

public sealed class UsuarioAtualService : IUsuarioAtualService
{
    private readonly IHttpContextAccessor _accessor;

    public UsuarioAtualService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    private ClaimsPrincipal? Usuario => _accessor.HttpContext?.User;

    public bool EstaAutenticado =>
        Usuario?.Identity?.IsAuthenticated == true;

    public int? UsuarioId
    {
        get
        {
            var id = Usuario?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(id, out var resultado) ? resultado : null;
        }
    }

    public bool EhAdministrador =>
        EstaAutenticado &&
        Usuario?.IsInRole(Perfis.Administrador) == true;
}