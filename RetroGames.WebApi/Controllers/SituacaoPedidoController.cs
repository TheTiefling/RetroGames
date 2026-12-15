using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configurations;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Authorize(Policy = Politicas.Administrador)]
[Route("api/[controller]")]
public sealed class SituacaoPedidoController : ControllerBase
{
    private readonly ISituacaoPedidoService _service;
    public SituacaoPedidoController(ISituacaoPedidoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<SituacaoPedidoResponseApiModel>>>> ListarAsync()
    {
        var situacoes = (await _service.ListarAsync()).Select(s => s.ParaResponse()).ToList();
        return Ok(new RetroGamesResponseApiModel<List<SituacaoPedidoResponseApiModel>>(situacoes));
    }
}
