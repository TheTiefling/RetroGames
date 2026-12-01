using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class PedidoController : ControllerBase
{
    private readonly IPedidoService _service;
    public PedidoController(IPedidoService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<PedidoResponseApiModel>>> FinalizarAsync(PedidoRequestApiModel request)
    {
        var pedido = await _service.FinalizarAsync(request.Itens.Select(i => new SolicitarItemPedidoServiceModel
        {
            IdJogo = i.IdJogo,
            Quantidade = i.Quantidade
        }).ToList());
        return StatusCode(StatusCodes.Status201Created,
            new RetroGamesResponseApiModel<PedidoResponseApiModel>(pedido.ParaResponse()));
    }

    [HttpGet("meus")]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<PedidoResponseApiModel>>>> ListarMeusAsync()
    {
        var pedidos = await _service.ListarMeusAsync();
        return Ok(new RetroGamesResponseApiModel<List<PedidoResponseApiModel>>(pedidos.Select(p => p.ParaResponse()).ToList()));
    }
}