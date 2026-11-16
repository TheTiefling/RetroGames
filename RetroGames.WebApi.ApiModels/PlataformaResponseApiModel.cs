using RetroGames.Model.Model;

namespace RetroGames.WebApi.ApiModels;

public class PlataformaResponseApiModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Fabricante { get; set; } = string.Empty;
    public int AnoLancamento { get; set; }

    public static PlataformaResponseApiModel DeModel(Plataforma p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Fabricante = p.Fabricante,
        AnoLancamento = p.AnoLancamento
    };
}
