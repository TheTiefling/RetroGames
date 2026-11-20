using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogoController : ControllerBase
{
    private readonly IJogoService _service;

    public JogoController(IJogoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>>
        ListarAsync([FromQuery] ListarJogoRequestApiModel request)
    {
        var (jogos, total) = await _service.ListarAsync(
            request.Busca,
            request.IdPlataforma,
            request.IdGenero,
            false,
            request.Pagina,
            request.TamanhoPagina
        );

        var pagina = new PaginaResponseApiModel<ListarJogoResponseApiModel>
        {
            Itens = jogos.Select(j => j.ParaResponse()).ToList(),
            Pagina = request.Pagina,
            TamanhoPagina = request.TamanhoPagina,
            TotalItens = total,
            TotalPaginas = total == 0
                ? 0
                : (int)Math.Ceiling((double)total / request.TamanhoPagina)
        };

        return Ok(
            new RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>(pagina)
        );
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>>
        BuscarPorIdAsync(int id)
    {
        var jogo = await _service.BuscarPorIdAsync(id);

        return Ok(
            new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>(
                jogo.ParaDetalheResponse()
            )
        );
    }
}