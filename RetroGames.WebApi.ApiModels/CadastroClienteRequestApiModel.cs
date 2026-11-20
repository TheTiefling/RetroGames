namespace RetroGames.WebApi.ApiModels;

public sealed class CadastroClienteRequestApiModel
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}
