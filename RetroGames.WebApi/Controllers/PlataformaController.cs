using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlataformaController : ControllerBase
{
    private readonly IPlataformaService _service;

    public PlataformaController(IPlataformaService service)
    {
        _service = service;
    }

    [AllowAnonymous]

    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>>> ListarAsync()
    {
        var plataformas = await _service.ListarAsync();
        var respostas = plataformas
            .Select(plataforma => plataforma.ParaResponse())
            .ToList();

        return Ok(new RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>(respostas));
    }

    [AllowAnonymous]

    [HttpGet("{id:int}", Name = "BuscarPlataformaPorId")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>> BuscarPorIdAsync(int id)
    {
        var plataforma = await _service.BuscarPorIdAsync(id);

        return Ok(new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>(
            plataforma.ParaResponse()));
    }

    [Authorize(Policy = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>> InserirAsync(
        InserirPlataformaRequestApiModel request)
    {
        var criada = await _service.InserirAsync(request.ParaModel());

        var resposta = new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>(
            criada.ParaResponse());

        return CreatedAtRoute(
            "BuscarPlataformaPorId",
            new { id = criada.Id },
            resposta);
    }

    [Authorize(Policy = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>>> AlterarAsync(
        int id,
        AlterarPlataformaRequestApiModel request)
    {
        var alterada = await _service.AlterarAsync(request.ParaModel(id));

        return Ok(new RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>(
            alterada.ParaResponse()));
    }

    [Authorize(Policy = "Administrador")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> ExcluirAsync(int id)
    {
        await _service.ExcluirAsync(id);

        return Ok(new RetroGamesResponseApiModel(ResponseCodes.SUCESSO.Code));
    }
}