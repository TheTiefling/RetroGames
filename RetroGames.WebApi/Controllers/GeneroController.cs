using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Model.Model;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configurations;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class GeneroController : ControllerBase
{
    private readonly IGeneroService _service;
    public GeneroController(IGeneroService service) => _service = service;

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarGeneroResponseApiModel>>>> ListarAsync()
    {
        var generos = (await _service.ListarAsync()).Select(g => g.ParaResponse()).ToList();
        return Ok(new RetroGamesResponseApiModel<List<ListarGeneroResponseApiModel>>(generos));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}", Name = "BuscarGeneroPorId")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarGeneroResponseApiModel>>> BuscarPorIdAsync(int id)
    {
        var genero = await _service.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarGeneroResponseApiModel>(genero.ParaResponse()));
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarGeneroResponseApiModel>>> InserirAsync(InserirGeneroRequestApiModel request)
    {
        var criado = await _service.InserirAsync(new Genero { Nome = request.Nome });
        var resposta = new RetroGamesResponseApiModel<ListarGeneroResponseApiModel>(criado.ParaResponse());
        return CreatedAtRoute("BuscarGeneroPorId", new { id = criado.Id }, resposta);
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarGeneroResponseApiModel>>> AlterarAsync(int id, AlterarGeneroRequestApiModel request)
    {
        var alterado = await _service.AlterarAsync(new Genero { Id = id, Nome = request.Nome });
        return Ok(new RetroGamesResponseApiModel<ListarGeneroResponseApiModel>(alterado.ParaResponse()));
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> ExcluirAsync(int id)
    {
        await _service.ExcluirAsync(id);
        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO.Code));
    }
}
