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

    public AutenticacaoController(IAutenticacaoService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpPost("cadastro")]
    public async Task<ActionResult<RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>>>
        CadastroAsync(CadastroClienteRequestApiModel request)
    {
        var usuario = await _service.CadastrarAsync(
            request.Nome,
            request.Email,
            request.Senha);

        var resposta = new RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>(
            new UsuarioAutenticadoResponseApiModel
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Perfil = "Cliente"
            });

        return StatusCode(StatusCodes.Status201Created, resposta);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>>>
        LoginAsync(LoginRequestApiModel request)
    {
        var usuario = await _service.AutenticarAsync(
            request.Email,
            request.Senha);

        if (usuario is null)
        {
            return Unauthorized(new RetroGamesResponseApiModel(
                ResponseCodes.CREDENCIAIS_INVALIDAS.Code,
                ResponseCodes.CREDENCIAIS_INVALIDAS.DefaultMessage));
        }

        var perfil = usuario.IdPerfil == 1 ? "Administrador" : "Cliente";

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, perfil)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true
            });

        return Ok(new RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>(
            new UsuarioAutenticadoResponseApiModel
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Perfil = perfil
            }));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> LogoutAsync()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO.Code));
    }

    [Authorize]
    [HttpGet("eu")]
    public ActionResult<RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>> Eu()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var nome = User.Identity?.Name ?? string.Empty;
        var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var perfil = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        if (!int.TryParse(id, out var usuarioId))
        {
            return Unauthorized(new RetroGamesResponseApiModel(
                ResponseCodes.NAO_AUTENTICADO.Code,
                ResponseCodes.NAO_AUTENTICADO.DefaultMessage));
        }

        return Ok(new RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>(
            new UsuarioAutenticadoResponseApiModel
            {
                Id = usuarioId,
                Nome = nome,
                Email = email,
                Perfil = perfil
            }));
    }
}
