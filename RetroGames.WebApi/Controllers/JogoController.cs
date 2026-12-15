using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogoController : ControllerBase
{
    private readonly IJogoService _service;
    public JogoController(IJogoService service) => _service = service;

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>> ListarAsync([FromQuery] ListarJogoRequestApiModel request)
    {
        var (jogos, total) = await _service.ListarAsync(request.Busca, request.IdPlataforma, request.IdGenero,
            request.IncluirInativos, request.Pagina, request.TamanhoPagina);
        var pagina = new PaginaResponseApiModel<ListarJogoResponseApiModel>
        {
            Itens = jogos.Select(j => j.ParaResponse()).ToList(),
            Pagina = request.Pagina,
            TamanhoPagina = request.TamanhoPagina,
            TotalItens = total,
            TotalPaginas = total == 0 ? 0 : (int)Math.Ceiling((double)total / request.TamanhoPagina)
        };
        return Ok(new RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>(pagina));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}", Name = "BuscarJogoPorId")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> BuscarPorIdAsync(int id)
    {
        var jogo = await _service.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>(jogo.ParaDetalheResponse()));
    }

    [Authorize(Policy = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> InserirAsync(InserirJogoRequestApiModel request)
    {
        var criado = await _service.InserirAsync(request.ParaModel(), request.IdsGeneros);
        var detalhe = await _service.BuscarPorIdAsync(criado.Id);
        var resposta = new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>(detalhe.ParaDetalheResponse());
        return CreatedAtRoute("BuscarJogoPorId", new { id = criado.Id }, resposta);
    }

    [Authorize(Policy = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> AlterarAsync(int id, AlterarJogoRequestApiModel request)
    {
        var alterado = await _service.AlterarAsync(request.ParaModel(id), request.IdsGeneros);
        var detalhe = await _service.BuscarPorIdAsync(alterado.Id);
        return Ok(new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>(detalhe.ParaDetalheResponse()));
    }

    [Authorize(Policy = "Administrador")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> DesativarAsync(int id)
    {
        await _service.DesativarAsync(id);
        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO.Code));
    }

    [Authorize(Policy = "Administrador")]
    [HttpPut("{id:int}/ativar")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> AtivarAsync(int id)
    {
        await _service.AtivarAsync(id);
        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO.Code));
    }
    [Authorize(Policy = "Administrador")]
    [HttpDelete("{id:int}/excluir")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> ExcluirAsync(int id)
    {
        await _service.ExcluirAsync(id);
        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO.Code));
    }}
