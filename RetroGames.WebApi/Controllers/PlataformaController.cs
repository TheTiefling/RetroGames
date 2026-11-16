using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlataformaController : ControllerBase
{
    private readonly IPlataformaService _service;

    public PlataformaController(IPlataformaService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<PlataformaResponseApiModel>>>> ListarAsync()
    {
        var lista = await _service.ListarAsync();
        var dtos = lista.Select(PlataformaResponseApiModel.DeModel).ToList();
        return Ok(new RetroGamesResponseApiModel<List<PlataformaResponseApiModel>>(dtos));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<PlataformaResponseApiModel>>> BuscarPorIdAsync(int id)
    {
        var plataforma = await _service.BuscarPorIdAsync(id);
        var dto = PlataformaResponseApiModel.DeModel(plataforma);
        return Ok(new RetroGamesResponseApiModel<PlataformaResponseApiModel>(dto));
    }
}
