using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configurations;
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
        var pedidos = (await _service.ListarMeusAsync()).Select(p => p.ParaResponse()).ToList();
        return Ok(new RetroGamesResponseApiModel<List<PedidoResponseApiModel>>(pedidos));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<PedidoResponseApiModel>>> BuscarPorIdAsync(int id)
    {
        var pedido = await _service.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<PedidoResponseApiModel>(pedido.ParaResponse()));
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<PedidoResponseApiModel>>>> ListarTodosAsync([FromQuery] int? idSituacao = null)
    {
        var pedidos = (await _service.ListarTodosAsync(idSituacao)).Select(p => p.ParaResponse()).ToList();
        return Ok(new RetroGamesResponseApiModel<List<PedidoResponseApiModel>>(pedidos));
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpPut("{id:int}/situacao")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> AlterarSituacaoAsync(int id, AlterarSituacaoPedidoRequestApiModel request)
    {
        await _service.AlterarSituacaoAsync(id, request.IdSituacao);
        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO.Code));
    }
}
