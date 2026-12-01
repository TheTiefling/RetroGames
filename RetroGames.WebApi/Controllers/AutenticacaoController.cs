using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoService _service;
    public AutenticacaoController(IAutenticacaoService service) => _service = service;

    [AllowAnonymous]
    [HttpPost("cadastrar")]
    [HttpPost("cadastro")]
    public async Task<ActionResult<RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>>> CadastroAsync(CadastroClienteRequestApiModel request)
    {
        var usuario = await _service.CadastrarAsync(request.Nome, request.Email, request.Senha);
        await CriarSessaoAsync(usuario, "Cliente");
        return StatusCode(StatusCodes.Status201Created,
            new RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>(ParaUsuarioResponse(usuario, "Cliente")));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>>> LoginAsync(LoginRequestApiModel request)
    {
        var usuario = await _service.AutenticarAsync(request.Email, request.Senha);
        if (usuario is null)
            return Unauthorized(new RetroGamesResponseApiModel(ResponseCodes.CREDENCIAIS_INVALIDAS.Code, ResponseCodes.CREDENCIAIS_INVALIDAS.DefaultMessage));
        var perfil = usuario.IdPerfil == 1 ? "Administrador" : "Cliente";
        await CriarSessaoAsync(usuario, perfil);
        return Ok(new RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>(ParaUsuarioResponse(usuario, perfil)));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> LogoutAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO.Code));
    }

    [Authorize]
    [HttpGet("eu")]
    public ActionResult<RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>> Eu()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(id, out var usuarioId))
            return Unauthorized(new RetroGamesResponseApiModel(ResponseCodes.NAO_AUTENTICADO.Code, ResponseCodes.NAO_AUTENTICADO.DefaultMessage));
        return Ok(new RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>(new UsuarioAutenticadoResponseApiModel
        {
            Id = usuarioId,
            Nome = User.Identity?.Name ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Perfil = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty
        }));
    }

    private async Task CriarSessaoAsync(RetroGames.Model.Model.Usuario usuario, string perfil)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, perfil)
        };
        var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidade),
            new AuthenticationProperties { IsPersistent = true, AllowRefresh = true });
    }

    private static UsuarioAutenticadoResponseApiModel ParaUsuarioResponse(RetroGames.Model.Model.Usuario usuario, string perfil) => new()
    {
        Id = usuario.Id,
        Nome = usuario.Nome,
        Email = usuario.Email,
        Perfil = perfil
    };
}